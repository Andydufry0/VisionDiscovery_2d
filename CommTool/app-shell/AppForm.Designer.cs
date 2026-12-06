namespace CommTool;

partial class AppForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows 窗体设计器生成的代码

    private void InitializeComponent()
    {
        this.SuspendLayout();
        // 
        // AppForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1284, 798);
        this.MinimumSize = new System.Drawing.Size(1000, 600);
        this.Name = "AppForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "通讯设置 (TCP/UDP/HTTP/Modbus/EIP/MQTT)";
        this.ResumeLayout(false);
    }

    #endregion
}
