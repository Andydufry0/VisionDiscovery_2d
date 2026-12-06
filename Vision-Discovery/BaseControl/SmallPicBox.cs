using System;
using System.Drawing;
using System.Windows.Forms;

/// <summary>
/// 轻量节点小窗显示控件：只负责"自适应窗口显示图片"。
/// 相比 <see cref="PicBox"/>，去掉了网格背景、滚轮缩放、左键拖动平移、双击自适应等交互，
/// 改用 PictureBox 内置的 <see cref="PictureBoxSizeMode.Zoom"/> 自动保持比例完整显示。
/// <para>保留的交互：左键点击 → 把当前图（拷一份，防共享引用被 Dispose 后崩溃）
/// 抛给主结果大图（<see cref="sendPicBoxImage"/> 事件，由 Shared.HandleImageReady 接手）。</para>
/// <para>仅用于节点小窗（PicBox_Node）；主结果大图仍用功能完整的 PicBox。</para>
/// </summary>
public class SmallPicBox : PictureBox
{
    /// <summary>点击小窗把图抛给主结果大图时触发（传出 Image）。</summary>
    public event Action<Image> sendPicBoxImage;
    /// <summary>同上，传出控件 Name（标题），便于主图框标识来源。</summary>
    public event Action<string> sendPicBoxTitle;

    public SmallPicBox()
    {
        this.Dock = DockStyle.Fill;
        this.SizeMode = PictureBoxSizeMode.Zoom; // 自适应窗口，保持原比例完整显示
        this.BackColor = Color.FromArgb(32, 32, 32);
        this.DoubleBuffered = true; // 减少换图闪烁
        this.TabStop = false;
        this.MouseClick += OnMouseClick;
    }

    private void OnMouseClick(object sender, MouseEventArgs e)
    {
        // 左键：把当前小窗的图抛到主结果大图显示
        if (this.Image == null) return;
        if (e.Button != MouseButtons.Left) return;

        // 拷一份再传出：源控件仍持有原图。否则同一张 Bitmap 被主图框也引用，
        // 小窗下次换图 Dispose 掉它后，主图框再读会抛 "Parameter is not valid"。
        Bitmap copy = null;
        try { copy = new Bitmap((Bitmap)this.Image); } catch { copy = null; }
        sendPicBoxImage?.Invoke(copy ?? this.Image);
        sendPicBoxTitle?.Invoke(this.Name);
    }
}
