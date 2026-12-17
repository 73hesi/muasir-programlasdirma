
namespace aptek
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();

            SuspendLayout();

            label1.Text = "Şəxsi kabinet";
            label1.Font = new Font("Arial", 20, FontStyle.Bold);
            label1.Location = new Point(85, 30);
            label1.AutoSize = true;

            label2.Text = "E-poçt:";
            label2.Location = new Point(40, 110);
            label2.AutoSize = true;

            textBox1.Location = new Point(130, 105);
            textBox1.Size = new Size(180, 27);

            label3.Text = "Şifrə:";
            label3.Location = new Point(40, 165);
            label3.AutoSize = true;

            textBox2.Location = new Point(130, 160);
            textBox2.Size = new Size(180, 27);
            textBox2.UseSystemPasswordChar = true;

            button1.Text = "Daxil ol";
            button1.Location = new Point(100, 225);
            button1.Size = new Size(150, 40);
            button1.BackColor = Color.DarkOrange;
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;

            ClientSize = new Size(360, 300);
            Controls.AddRange(new Control[]
            {
                label1, label2, label3,
                textBox1, textBox2, button1
            });

            Text = "Daxil ol";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
