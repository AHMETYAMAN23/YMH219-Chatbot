namespace Chatbot;

partial class MainForm
{
    /// <summary>
    /// Tasarımcı değişkeni.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Kullanılan kaynakları temizler.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 680);
        Font = new Font("Segoe UI", 9.75F);
        MinimumSize = new Size(760, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 – LLM ile Sohbet Botu";
    }

    #endregion
}
