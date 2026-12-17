
namespace aptek
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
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
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            button1 = new Button();

            SuspendLayout();

            label1.Text = "Qeydiyyat";
            label1.Font = new Font("Arial", 20, FontStyle.Bold);
            label1.Location = new Point(100, 25);
            label1.AutoSize = true;

            label2.Text = "Ad:";
            label2.Location = new Point(40, 100);
            label2.AutoSize = true;

            textBox1.Location = new Point(130, 95);
            textBox1.Size = new Size(180, 27);

            label3.Text = "E-poçt:";
            label3.Location = new Point(40, 150);
            label3.AutoSize = true;

            textBox2.Location = new Point(130, 145);
            textBox2.Size = new Size(180, 27);

            label4.Text = "Şifrə:";
            label4.Location = new Point(40, 200);
            label4.AutoSize = true;

            textBox3.Location = new Point(130, 195);
            textBox3.Size = new Size(180, 27);
            textBox3.UseSystemPasswordChar = true;

            button1.Text = "Qeydiyyatdan keç";
            button1.Location = new Point(90, 260);
            button1.Size = new Size(180, 40);
            button1.BackColor = Color.DarkOrange;
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;

            ClientSize = new Size(360, 340);
            Controls.AddRange(new Control[]
            {
                label1, label2, label3, label4,
                textBox1, textBox2, textBox3, button1
            });

            Text = "Qeydiyyat";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
