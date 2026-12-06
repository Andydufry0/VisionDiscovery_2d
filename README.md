# EdgeMatchCpp —— 模板匹配 C++ 引擎

本分支只放模板匹配算法本体（从 `VisionDiscovery_2d` 主分支的 `EdgeMatchCpp/` 目录拆出），
算法在根目录，可单独 clone / 编译 / 做基准，不依赖 .NET。

## 目录

| 路径 | 说明 |
| --- | --- |
| `src/` | 匹配内核：`edge_matcher`（匹配主流程）、`edge_template`（模板+建模）、`gray_pyramid`（金字塔）、`template_mask`（掩膜）、`img_proc`（Sobel/梯度）、`roi_crop`（纠偏裁剪）、`json`（模板存取）、`par`（并行） |
| `tools/bench.cpp` | 基准程序（对照 C# 版耗时） |
| `csharp_ref/` | C# 参考实现（`edge_match_ref`），逐像素对齐验证用 |
| `CMakeLists.txt` | CMake 工程（C++17、MSVC `/arch:AVX2`，运行时另有标量回退检测） |

## 编译

需要 CMake ≥ 3.20、MSVC（VS2022）、OpenCV 4.x（含 core/imgproc/imgcodecs）。

```bash
cmake -S . -B build -DOpenCV_DIR=<opencv>/build
cmake --build build --config Release
./build/Release/edge_match_bench
```

产物：静态库 `edge_match`、可执行 `edge_match_bench`。

## 与 C# 版的关系

- 算法与主分支 `Vision-Discovery/Edge-Match/`（C#）一一对应，改一处要同步另一处。
- 精度红线同主分支约定：`RefineWindow` 每层为 2、`CoarsePointDiv=1`、`CoarseAngleStep=6`、
  `MinAngleStep=0.5`；粗层「角度精修/按偏移排序/点抽样」默认全关。
- 掩膜在建模期过滤点集，匹配期零开销（与 C# 版口径一致）。
- SIMD 走 AVX2（等价 `Vector256`），不支持的机器自动走标量路径，结果一致。
