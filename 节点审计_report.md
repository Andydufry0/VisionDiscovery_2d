# Vision-Discovery 节点输入→输出完整性审计报告

> 审计范围：`Vision-Discovery/Nodes_2d/` 下全部图像处理/计算/匹配/标定节点（共 63 个）。

> 方法：结构化扫描（基类、输入输出、显示框、TransferData、共享 Mat 引用）+ 重点节点深度阅读。

## 一、本次已落地修复

1. **`ST.Library.UI/NodeEditor/STNode.cs` — `OnDisplayChecked()`**  
   原实现调用 `GetInputOptions()`，而该方法因 `LetGetOptions` 默认 `false` 永远返回 `null`，导致勾选显示框后的重算对**全部节点失效**——这是“FitLine 等点了显示框却不出结果”的全局根因。改为直接遍历 `_InputOptions` 重放输入，一处修复覆盖约 49 个标准节点。

2. **`Nodes_2d/Distance/AveragePoint.cs`**  
   新增 `count == 0` 除零保护：上游传空点集时不再 `DivideByZeroException` 崩溃。

## 二、核心机制（便于理解下列清单）

- **显示框**：节点用 `CheckBox1`/`CheckBox2`（均继承 `NodeCheckBox`）。勾选时 `NodeCheckBox.OnMouseClick` 调用 `Owner.OnDisplayChecked()` 触发重算；个别节点（MatchGradient、FitLine）还自带 `ValueChanged` 重跑。
- **结果下发**：`MatNodeBase` 子类统一走 `EmitAndShow(outMat.TransferData + CreatNodeWindow(..., displayCheckBox.Checked))`；其余节点在 `op_DataTransfer` 处理器内计算并 `TransferData`。
- **显示门控**：多数节点用 `if(displayCheckBox.Checked)` 或把 `Checked` 作为 `CreatNodeWindow` 的 display 参数；**标记类节点**（Distance/Region 的 Mark 节点）改为往共享画布 `Shared.mResultMat` 绘制，不单独开窗口——属设计行为，非缺陷。
- **ROI 偏移**：带 ROI 的节点（FindContours/GetROI/FindPoints 等）输出 `MatRect.rect` 为原始图像坐标偏移，下游用 `inMatdata.rect.TopLeft` 补偿，逻辑一致。

## 三、全节点清单

| 文件 | 类 | 基类 | 输入 | 输出 | 显示框 | 状态/备注 |
|---|---|---|---|---|---|---|
| CamInerParamCalib.cs | CamInerParamCalib | STNode | - | CamParam:string | 有 | 结构正常。 |
| GetCorners.cs | GetCorners | STNode | IN:Mat | - | 有 | 结构正常。 |
| HandEyeCalibration.cs | HandEyeCalibration | STNode | - | OUT:Mat, Area:int | 有 | 已深读。桩节点：‘开始’按钮为空，输出从未 TransferData，功能未完成。 |
| ImageRemoveDeform.cs | ImageRemoveDeform | STNode | IN:Mat | OUT:Mat | 有 | 结构正常。 |
| ImgFileRemoveDeform.cs | ImgFileRemoveDeform | STNode | - | OUT:string | 有 | 结构正常。 |
| AveragePoint.cs | AveragePoint | STNode | - | - | 有 | 已深读。已补 count==0 除零保护。 |
| PointCircleAngle.cs | PointCircleAngle | STNode | P2F:Point2f | A:float | 有 | 结构正常。 |
| PointCircleDistance.cs | PointCircleDistance | STNode | P2F:Point2f, Circle:CircleSegment | Dist:float | 无 | 已深读。标记类节点，往 Shared.mResultMat 画线，设计上无独立窗口，非缺陷。 |
| PointLineDistance.cs | PointLineDistance | STNode | P2F:Point2f, Line:Line2D | F:float | 无 | 标记类节点（往 Shared.mResultMat 绘制，无独立窗口），设计行为。 |
| PointPointAngle.cs | PointPointAngle | STNode | P2F-1:Point2f, P2F-2:Point2f | A:float | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| PointPointDistance.cs | PointPointDistance | STNode | P2F:Point2f, P2F:Point2f | Dist:float | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| PointsLineDistance.cs | PointsLineDistance | STNode | [P2F]:List<Point2f>, Line:Line2D | Dist:float | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| SubPixelPoint.cs | SubPixelPoint | STNode | IN:MatRect, P2F:Point2f | P2F:Point2f | 无 | 结构正常。 |
| SubPixelPoints.cs | SubPixelPoints | STNode | IN:MatRect, [P2F]:List<Point2f> | [P2F]:List<Point2f> | 无 | 结构正常。 |
| Bilateral.cs | Bilateral | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| BlackHat.cs | BlackHat | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| Blur.cs | Blur | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| Dilated.cs | Dilated | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| Eroded.cs | Eroded | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| GaussianBlur.cs | GaussianBlur | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| MedianBlur.cs | MedianBlur | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| WhiteHat.cs | WhiteHat | MatNodeBase | - | - | 有 | MatNodeBase 子类，经 EmitAndShow 统一下发+显示。 |
| CutContourOutputImg.cs | CutContourOutputImg | STNode | IN:MatRect | OUT:MatRect, [OUT]:List<MatRect> | 有 | 结构正常。 |
| FindContours.cs | FindContours | STNode | IN:MatRect | - | 有 | 已深读。轮廓/旋转矩形输出，ROI 偏移一致；无轮廓时不下发(合理)。 |
| GetContourArea.cs | GetContourArea | STNode | - | OUT:int | 无 | 结构正常。 |
| ShapeCombine.cs | ShapeCombine | STNode | - | - | 有 | 结构正常。 |
| DrawPoints.cs | DrawPoints | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| FindCircle.cs | FindCircle | STNode | IN:MatRect | - | 有 | 结构正常。 |
| FindFanshapedPoints.cs | FindFanshapedPoints | STNode | IN:MatRect | - | 有 | 结构正常。 |
| FindHFCircle.cs | FindHFCircle | STNode | IN:MatRect | OUT:MatRect, End:bool | 有 | 结构正常。 |
| FindPoints.cs | FindPoints | STNode | IN:MatRect | - | 有 | 已深读。ROI 偏移 inMatdata.rect.TopLeft 处理正确；共享画布无判空(异常流风险低)。 |
| FindTrajectory.cs | FindTrajectory | STNode | IN:MatRect | - | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| FitLine.cs | FitLine | STNode | - | Line:Line2D | 有 | 已深读。用 Usable() 守卫共享 Mat；勾选框门控显示；此前因全局 OnDisplayChecked 失效而‘点了没出’，本次修复后解决。 |
| GetFarPoint.cs | GetFarPoint | STNode | [P2F]:List<Point2f> | P2F:Point2f | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| GetMiddleLine.cs | GetMiddleLine | STNode | IN:MatRect | - | 有 | 结构正常。 |
| LineLineIntersection.cs | LineLineIntersection | STNode | Line-1:Line2D, Line-2:Line2D | P2F:Point2f | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| GetSetHSV.cs | GetSetHSV | STNode | IN:MatRect | H:MatRect | 有 | 结构正常。 |
| SetHSV.cs | SetHSV | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| Blob.cs | Blob | STNode | IN:MatRect | Out:MatRect, [C]:List<Point2f> | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| Canny.cs | Canny | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| ContrastBright.cs | ContrastBright | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| EqualizeHist.cs | EqualizeHist | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| ImageDown.cs | ImageDown | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| Threshold.cs | Threshold | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| ToGray.cs | ToGray | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| ImageSource.cs | ImageSource | STNode,ISTNodePropertyFilter | - | OUT:MatRect | 无 | 已深读。健壮；运行即设置 Shared.ImgScr/mResultMat；相机/本地图两源统一显示。 |
| MatNodeBase.cs | ? | ? | - | OUT:MatRect | 有 | 结构正常。 |
| MatchGradient.cs | MatchGradient | STNode | IN:MatRect | OUT:MatRect | 有 | 已深读。模板取用 Current 优先+磁盘兜底；仅画框；颜色/粗细进属性面板且改动即重跑；完全满足之前要求。 |
| PaddleOCR.cs | PaddleOCR | STNode | IN:MatRect | OCR:string | 有 | 结构正常。 |
| EndCycle.cs | EndCycle | STNode | IN:MatRect, float:float, Bool:bool | - | 无 | 结构正常。 |
| StartCycle.cs | StartCycle | STNode | [IN]:List<MatRect> | OUT:MatRect | 有 | 结构正常。 |
| InPutCode.cs | InPutCode | STNode | IN:MatRect | ret1:string, ret2:string | 有 | 已深读。桩节点：脚本输出未接回 outdata1/outdata2，输出从未下发。 |
| InPutForm.cs | ? | ? | - | - | 无 | 结构正常。 |
| RotRectdata.cs | RotRectdata | STNode | - | A:float | 有 | 结构正常。 |
| RotRectdatas.cs | RotRectdatas | STNode | - | A:float | 无 | 结构正常。 |
| BarCode_Image.cs | BarCode_Image | STNode | IN:Image | OUT:string | 有 | 结构正常。 |
| Barcode.cs | Barcode | STNode | IN:MatRect | OUT:string | 有 | 结构正常。 |
| QRcode.cs | QRcode | STNode | IN:MatRect | OUT:string | 有 | 引用 Shared.ImgScr/mResultMat 但无判空；正常流水线安全，未先运行图像源时可能空引用。 |
| CircleMark.cs | CircleMark | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| GetROI.cs | GetROI | STNode | IN:MatRect | OUT:MatRect | 有 | 已深读。SubMat 输出并带 rect 偏移，下游补偿正确。 |
| PolygonMark.cs | PolygonMark | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| RectMark.cs | RectMark | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |
| WhitePixels.cs | WhitePixels | STNode | IN:MatRect | OUT:MatRect | 有 | 结构正常。 |

> 注：`MatNodeBase` 子类（Bilateral/Blur/Dilated/Eroded/GaussianBlur/MedianBlur/BlackHat/WhiteHat）的输入输出在基类 `InitMatNode` 中统一声明为 `IN: MatRect` / `OUT: MatRect`，上表以“-”表示，并非缺失。


## 四、确认的问题与后续建议

### 已修复

- 全局显示框重算失效（`OnDisplayChecked` 空操作）——已修复，覆盖全部标准节点。
- `AveragePoint` 除零崩溃——已加保护。

### 桩节点（功能未完成，非崩溃，建议排期实现）

- **HandEyeCalibration**（`HandEyeCalibration.cs`）：声明了输出 `OUT:Mat, Area:int`，但运行逻辑中从未调用 `TransferData`，下游收不到数据；触发按钮（如“开始”）目前为空实现，属占位桩节点。

- **InPutCode**（`InPutCode.cs`）：声明了输出 `ret1:string, ret2:string`，但运行逻辑中从未调用 `TransferData`，下游收不到数据；触发按钮（如“开始”）目前为空实现，属占位桩节点。


### 健壮性建议（非紧急，正常流水线不受影响）

- 多个节点直接对 `Shared.mResultMat` / `Shared.ImgScr` 绘制而无判空（如 Distance 的标记节点、FindPoints、FindContours 等）。正常流程中图像源会先设置这些全局量，故不崩；但若在“未运行图像源”情况下单独触发下游节点会空引用。建议抽一个 `Shared.Usable(Mat)` 守卫或在使用前判空。

- `HandEyeCalibration` / `InPutCode` 的“运行/开始”按钮逻辑为空，属占位实现，需要真实算法接入（相机标定、脚本返回值回填输出）。


### 不一致项（可选统一）

- 结果显示门控方式不统一：大部分用 `displayCheckBox.Checked` 门控，少数节点（如 QRcode、BarCode_Image、GetFarPoint、LineLineIntersection 等）调用 `CreatNodeWindow` 时未传勾选框（即总是显示）。若需严格“勾选才显示”，可统一改为门控。
