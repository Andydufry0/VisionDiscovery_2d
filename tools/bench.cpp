// ============================================================
// 测试 / 基准程序 —— 用于对比 C++ 版与 C# 版模板匹配的效率与准确性。
//
// 用法：
//   edge_match_bench <模板.json> <图片路径...> [选项]
//   edge_match_bench --build cx,cy,rw,rh,angle --save-template out.json <图片>
//
// 选项：
//   --repeat N            重复匹配 N 次（默认 1）
//   --warmup N            预热 N 次（不计入统计，默认 1）
//   --minscore F          相似度阈值（默认 0.7）
//   --angle-start D       起始角度（默认 -180）
//   --angle-extent D      角度范围（默认 360）
//   --edge-threshold F    边缘阈值（默认 40）
//   --greediness F        贪婪度（默认 0.9）
//   --coarse-step D       粗层角度步长（默认 6）
//   --csv                 每次运行输出一行 CSV（便于与 C# 端对比画图）
//   --quiet               只输出汇总
//
// 输出口径与 C# 节点日志一致：分数 / 角度 / 位置 / 耗时（粗扫/细化/梯度/亚像素）。
// ============================================================
#include "edge_matcher.h"
#include "edge_template.h"
#include "img_proc.h"
#include "match_result.h"
#include "par.h"
#include "roi_crop.h"

#include <opencv2/core.hpp>
#include <opencv2/imgcodecs.hpp>
#include <opencv2/imgproc.hpp>

#include <algorithm>
#include <cstdio>
#include <cstring>
#include <fstream>
#include <sstream>
#include <string>
#include <vector>

namespace {

std::string load_file(const char* path, std::string& err) {
    std::ifstream f(path, std::ios::binary);
    if (!f) {
        err = std::string("无法打开文件：") + path;
        return "";
    }
    std::ostringstream ss;
    ss << f.rdbuf();
    return ss.str();
}

// 把 OpenCV 读到的图转成 8 位行连续灰度（与 C# 节点 GetGray 同样的三件事：
// 位深压到 8U / 通道转灰度 / 非连续克隆）
bool image_to_gray(const char* path, std::vector<std::uint8_t>& data, int& w, int& h,
                   std::string& err) {
    cv::Mat img = cv::imread(path, cv::IMREAD_UNCHANGED);
    if (img.empty()) {
        err = std::string("无法读取图片：") + path;
        return false;
    }
    cv::Mat work = img;
    if (work.depth() != CV_8U) {
        double scale = work.depth() == CV_16U ? 1.0 / 256.0 : 255.0;
        cv::Mat conv;
        cv::convertScaleAbs(work, conv, scale);
        work = conv;
    }
    if (work.channels() != 1) {
        cv::Mat gray;
        if (work.channels() == 2) {
            cv::extractChannel(work, gray, 0);
        } else {
            int code = work.channels() >= 4 ? cv::COLOR_BGRA2GRAY : cv::COLOR_BGR2GRAY;
            cv::cvtColor(work, gray, code);
        }
        work = gray;
    }
    if (!work.isContinuous()) work = work.clone();

    w = work.cols;
    h = work.rows;
    data.assign(work.data, work.data + static_cast<size_t>(w) * h);
    return true;
}

void print_usage() {
    std::printf(
        "用法:\n"
        "  edge_match_bench <模板.json> <图片...> [选项]\n"
        "  edge_match_bench --build cx,cy,rw,rh,angle --save-template out.json <图片>\n"
        "选项: --repeat N  --warmup N  --minscore F  --angle-start D  --angle-extent D\n"
        "      --edge-threshold F  --greediness F  --coarse-step D  --csv  --quiet\n");
}

} // namespace

int main(int argc, char** argv) {
    std::printf("EdgeMatchCpp（C++17 + OpenCV %s，AVX2=%s，并行度=%d）\n",
                CV_VERSION, edge::have_avx2() ? "开" : "关", edge::Par::dop());

    if (argc < 3) {
        print_usage();
        return 1;
    }

    // ---- 解析参数 ----
    bool buildMode = false;
    double bx = 0, by = 0, bAngle = 0;
    int bw = 0, bh = 0;
    std::string saveTplPath;
    int repeat = 1, warmup = 1;
    bool csv = false, quiet = false;
    edge::EdgeMatcher::Options mopt;
    std::vector<std::string> images;
    std::string tplPath;

    for (int i = 1; i < argc; ++i) {
        std::string a = argv[i];
        auto need = [&](const char* name) -> double {
            if (i + 1 >= argc) {
                std::fprintf(stderr, "选项 %s 缺少参数\n", name);
                std::exit(1);
            }
            return std::atof(argv[++i]);
        };
        if (a == "--build") {
            buildMode = true;
            if (i + 1 >= argc) { std::fprintf(stderr, "--build 缺少参数\n"); return 1; }
            std::string spec = argv[++i];
            std::replace(spec.begin(), spec.end(), ',', ' ');
            std::istringstream ss(spec);
            ss >> bx >> by >> bw >> bh >> bAngle;
            if (ss.fail()) { std::fprintf(stderr, "--build 格式应为 cx,cy,rw,rh,angle\n"); return 1; }
        } else if (a == "--save-template") {
            if (i + 1 >= argc) { std::fprintf(stderr, "--save-template 缺少参数\n"); return 1; }
            saveTplPath = argv[++i];
        } else if (a == "--repeat") repeat = std::max(1, static_cast<int>(need("--repeat")));
        else if (a == "--warmup") warmup = std::max(0, static_cast<int>(need("--warmup")));
        else if (a == "--minscore") mopt.MinScore = static_cast<float>(need("--minscore"));
        else if (a == "--angle-start") mopt.AngleStart = need("--angle-start");
        else if (a == "--angle-extent") mopt.AngleExtent = need("--angle-extent");
        else if (a == "--edge-threshold") mopt.EdgeThreshold = static_cast<float>(need("--edge-threshold"));
        else if (a == "--greediness") mopt.Greediness = static_cast<float>(need("--greediness"));
        else if (a == "--coarse-step") mopt.CoarseAngleStep = need("--coarse-step");
        else if (a == "--csv") csv = true;
        else if (a == "--quiet") quiet = true;
        else if (!tplPath.empty() || buildMode) images.push_back(a);
        else tplPath = a;
    }
    if (images.empty()) {
        std::fprintf(stderr, "缺少图片路径\n");
        print_usage();
        return 1;
    }

    // ---- 读第一张图 ----
    std::vector<std::uint8_t> gray;
    int w = 0, h = 0;
    std::string err;
    if (!image_to_gray(images[0].c_str(), gray, w, h, err)) {
        std::fprintf(stderr, "%s\n", err.c_str());
        return 1;
    }
    std::printf("图片: %s (%dx%d)\n", images[0].c_str(), w, h);

    // ---- 模板：加载或现场建 ----
    edge::EdgeTemplate tpl;
    if (buildMode) {
        std::printf("现场建模板: center=(%.0f,%.0f) size=%dx%d angle=%.1f°\n",
                    bx, by, bw, bh, bAngle);
        std::vector<std::uint8_t> roi;
        int roiW = 0, roiH = 0;
        if (!edge::crop_rotated(gray.data(), w, h,
                                static_cast<float>(bx), static_cast<float>(by),
                                bw, bh, static_cast<float>(bAngle), roi, roiW, roiH)) {
            std::fprintf(stderr, "ROI 裁剪失败\n");
            return 1;
        }
        edge::EdgeTemplate::Options bopt;
        bopt.EdgeThreshold = mopt.EdgeThreshold;
        tpl = edge::EdgeTemplate::build(roi.data(), roiW, roiH, bopt);
        tpl.TplCenterX = static_cast<float>(bx);
        tpl.TplCenterY = static_cast<float>(by);
        if (!tpl.BuildWarning.empty())
            std::printf("建模警告: %s\n", tpl.BuildWarning.c_str());
        if (!saveTplPath.empty()) {
            std::ofstream f(saveTplPath, std::ios::binary);
            f << tpl.to_json();
            std::printf("模板已保存: %s（可被 C# 版直接加载）\n", saveTplPath.c_str());
        }
    } else {
        std::string json = load_file(tplPath.c_str(), err);
        if (json.empty()) {
            std::fprintf(stderr, "%s\n", err.c_str());
            return 1;
        }
        if (!edge::EdgeTemplate::from_json(json.data(), json.size(), tpl, err)) {
            std::fprintf(stderr, "模板解析失败: %s\n", err.c_str());
            return 1;
        }
        std::printf("模板: ROI=%dx%d 中心=(%.0f,%.0f) 层=%zu 第0层点数=%d%s\n",
                    tpl.RoiW, tpl.RoiH, tpl.TplCenterX, tpl.TplCenterY,
                    tpl.Levels.size(),
                    tpl.Levels.empty() ? 0 : tpl.Levels[0].Count,
                    tpl.has_mask() ? "（带掩膜）" : "");
        if (tpl.Levels.empty()) {
            std::fprintf(stderr, "模板没有可用层\n");
            return 1;
        }
    }

    edge::EdgeMatcher matcher(
        std::shared_ptr<const edge::EdgeTemplate>(
            std::make_shared<edge::EdgeTemplate>(std::move(tpl))), mopt);

    // ---- 对每张图循环匹配 ----
    struct Stat {
        double sum = 0, mn = 1e30, mx = 0;
        int n = 0;
        void add(double v) { sum += v; mn = std::min(mn, v); mx = std::max(mx, v); ++n; }
        double avg() const { return n ? sum / n : 0; }
    };
    Stat stTotal, stCoarse, stRefine, stSub;
    int foundCount = 0;
    double firstScore = 0, firstAngle = 0, firstX = 0, firstY = 0;
    bool haveFirst = false;

    for (size_t im = 0; im < images.size(); ++im) {
        if (im > 0) {
            if (!image_to_gray(images[im].c_str(), gray, w, h, err)) {
                std::fprintf(stderr, "%s\n", err.c_str());
                return 1;
            }
            std::printf("图片: %s (%dx%d)\n", images[im].c_str(), w, h);
        }

        for (int r = 0; r < warmup + repeat; ++r) {
            auto res = matcher.match(gray.data(), w, h);
            bool isWarmup = r < warmup;

            if (!quiet && !isWarmup) {
                if (res && res->Found) {
                    std::printf("  [%d] 找到  分数=%.3f 角度=%.2f° 位置=(%.1f,%.1f)  "
                                "耗时=%.1fms（粗扫 %.1f / 细化 %.1f / 梯度 %.1f / 亚像素 %.1f）\n",
                                r - warmup, res->Score, res->AngleDeg, res->X, res->Y,
                                res->TotalMs, matcher.CoarseMs, matcher.RefineMs,
                                matcher.grad_ms(), matcher.SubpixelMs);
                } else if (res) {
                    std::printf("  [%d] 未找到（最高分 %.3f < 阈值 %.2f）  耗时=%.1fms  "
                                "[diag 层=%d 粗层点=%d 粗扫原始=%d NMS后=%d]\n",
                                r - warmup, res->Score, matcher.opt().MinScore, res->TotalMs,
                                matcher.DiagLvTop, matcher.DiagTopPoints,
                                matcher.DiagCoarseRaw, matcher.DiagCoarseKept);
                } else {
                    std::printf("  [%d] 无候选（%s）  耗时=%.1fms  "
                                "[diag 层=%d 粗层点=%d 粗扫原始=%d NMS后=%d]\n",
                                r - warmup,
                                matcher.last_error().empty() ? "-" : matcher.last_error().c_str(),
                                matcher.TotalMs,
                                matcher.DiagLvTop, matcher.DiagTopPoints,
                                matcher.DiagCoarseRaw, matcher.DiagCoarseKept);
                }
                if (!matcher.last_warning().empty())
                    std::printf("      警告: %s\n", matcher.last_warning().c_str());
            }
            if (csv && !isWarmup) {
                std::printf("CSV,%s,%d,%s,%.4f,%.2f,%.1f,%.1f,%.1f,%.1f,%.1f\n",
                            images[im].c_str(), r - warmup,
                            (res && res->Found) ? "FOUND" : "MISS",
                            res ? res->Score : -1.0, res ? res->AngleDeg : 0.0,
                            res ? res->TotalMs : matcher.TotalMs,
                            matcher.CoarseMs, matcher.RefineMs, matcher.grad_ms(),
                            matcher.SubpixelMs);
            }
            if (isWarmup) continue;

            double t = res ? res->TotalMs : matcher.TotalMs;
            stTotal.add(t);
            stCoarse.add(matcher.CoarseMs);
            stRefine.add(matcher.RefineMs);
            stSub.add(matcher.SubpixelMs);
            if (res && res->Found) ++foundCount;
            if (!haveFirst) {
                haveFirst = true;
                if (res) {
                    firstScore = res->Score;
                    firstAngle = res->AngleDeg;
                    firstX = res->X;
                    firstY = res->Y;
                }
            }
        }
    }

    // ---- 汇总 ----
    std::printf("\n---- 汇总（%d 次有效运行，预热 %d 次）----\n", stTotal.n, warmup);
    std::printf("找到率   : %d/%d\n", foundCount, stTotal.n);
    std::printf("总耗时   : 平均 %.2fms  最小 %.2fms  最大 %.2fms\n",
                stTotal.avg(), stTotal.mn, stTotal.mx);
    std::printf("  粗扫   : 平均 %.2fms\n", stCoarse.avg());
    std::printf("  细化   : 平均 %.2fms\n", stRefine.avg());
    std::printf("  亚像素 : 平均 %.2fms\n", stSub.avg());
    if (haveFirst && foundCount > 0)
        std::printf("首次结果 : 分数=%.4f 角度=%.2f° 位置=(%.1f,%.1f)\n"
                    "           （与 C# 版对比：分数差 <0.001、位置差 <0.5px、角度差 <0.1° 视为一致）\n",
                    firstScore, firstAngle, firstX, firstY);
    return 0;
}
