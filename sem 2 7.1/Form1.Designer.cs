namespace sem_2_7._1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {

            panelLeft = new Panel();
            panelRight = new Panel();
            panelCenter = new Panel();

            lblProgramBuffer = new Label();
            txtProgram = new TextBox();
            lblLinesCount = new Label();
            txtLinesCount = new TextBox();
            btnGenerate = new Button();
            btnClearProgram = new Button();

            lblFileBuffer = new Label();
            txtFile = new TextBox();
            btnLoadFile = new Button();
            btnSaveFile = new Button();
            btnClearFile = new Button();

            btnCopyToFile = new Button();
            btnCopyToProgram = new Button();

            panelLeft.BackColor = SystemColors.Control;
            panelLeft.Controls.Add(lblProgramBuffer);
            panelLeft.Controls.Add(txtProgram);
            panelLeft.Controls.Add(lblLinesCount);
            panelLeft.Controls.Add(txtLinesCount);
            panelLeft.Controls.Add(btnGenerate);
            panelLeft.Controls.Add(btnClearProgram);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(350, 600);
            panelLeft.TabIndex = 0;

            lblProgramBuffer.AutoSize = true;
            lblProgramBuffer.Location = new Point(10, 10);
            lblProgramBuffer.Name = "lblProgramBuffer";
            lblProgramBuffer.Size = new Size(130, 15);
            lblProgramBuffer.Text = "Программный буфер";
            lblProgramBuffer.TabIndex = 0;

            txtProgram.Location = new Point(10, 35);
            txtProgram.Multiline = true;
            txtProgram.Name = "txtProgram";
            txtProgram.ScrollBars = ScrollBars.Vertical;
            txtProgram.Size = new Size(330, 450);
            txtProgram.TabIndex = 1;
            txtProgram.Font = new Font("Consolas", 10F);

            lblLinesCount.AutoSize = true;
            lblLinesCount.Location = new Point(10, 495);
            lblLinesCount.Name = "lblLinesCount";
            lblLinesCount.Size = new Size(105, 15);
            lblLinesCount.Text = "Количество строк";
            lblLinesCount.TabIndex = 2;

            txtLinesCount.Location = new Point(10, 515);
            txtLinesCount.Name = "txtLinesCount";
            txtLinesCount.Size = new Size(150, 23);
            txtLinesCount.TabIndex = 3;
            txtLinesCount.Text = "100";

            btnGenerate.Location = new Point(10, 550);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 40);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Сгенерировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            btnClearProgram.Location = new Point(190, 515);
            btnClearProgram.Name = "btnClearProgram";
            btnClearProgram.Size = new Size(150, 75);
            btnClearProgram.TabIndex = 5;
            btnClearProgram.Text = "Очистить\r\nпрограммный\r\nбуфер";
            btnClearProgram.UseVisualStyleBackColor = true;
            btnClearProgram.Click += btnClearProgram_Click;

            panelRight.BackColor = SystemColors.Control;
            panelRight.Controls.Add(lblFileBuffer);
            panelRight.Controls.Add(txtFile);
            panelRight.Controls.Add(btnLoadFile);
            panelRight.Controls.Add(btnSaveFile);
            panelRight.Controls.Add(btnClearFile);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(600, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(350, 600);
            panelRight.TabIndex = 1;

            lblFileBuffer.AutoSize = true;
            lblFileBuffer.Location = new Point(10, 10);
            lblFileBuffer.Name = "lblFileBuffer";
            lblFileBuffer.Size = new Size(90, 15);
            lblFileBuffer.Text = "Файловый буфер";
            lblFileBuffer.TabIndex = 0;

            txtFile.Location = new Point(10, 35);
            txtFile.Multiline = true;
            txtFile.Name = "txtFile";
            txtFile.ScrollBars = ScrollBars.Vertical;
            txtFile.Size = new Size(330, 450);
            txtFile.TabIndex = 1;
            txtFile.Font = new Font("Consolas", 10F);

            btnLoadFile.Location = new Point(10, 495);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(220, 40);
            btnLoadFile.TabIndex = 2;
            btnLoadFile.Text = "Загрузить из файла\r\nв файловый буфер";
            btnLoadFile.UseVisualStyleBackColor = true;
            btnLoadFile.Click += btnLoadFile_Click;

            btnSaveFile.Location = new Point(10, 540);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(220, 50);
            btnSaveFile.TabIndex = 3;
            btnSaveFile.Text = "Сохранить из файлового\r\nбуфера в файл";
            btnSaveFile.UseVisualStyleBackColor = true;
            btnSaveFile.Click += btnSaveFile_Click;

            btnClearFile.Location = new Point(240, 495);
            btnClearFile.Name = "btnClearFile";
            btnClearFile.Size = new Size(100, 95);
            btnClearFile.TabIndex = 4;
            btnClearFile.Text = "Очистить\r\nфайловый\r\nбуфер";
            btnClearFile.UseVisualStyleBackColor = true;
            btnClearFile.Click += btnClearFile_Click;

            panelCenter.BackColor = SystemColors.Control;
            panelCenter.Controls.Add(btnCopyToFile);
            panelCenter.Controls.Add(btnCopyToProgram);
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(350, 0);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new Size(250, 600);
            panelCenter.TabIndex = 2;

            btnCopyToFile.Location = new Point(50, 200);
            btnCopyToFile.Name = "btnCopyToFile";
            btnCopyToFile.Size = new Size(150, 40);
            btnCopyToFile.TabIndex = 0;
            btnCopyToFile.Text = "=>";
            btnCopyToFile.UseVisualStyleBackColor = true;
            btnCopyToFile.Click += btnCopyToFile_Click;

            btnCopyToProgram.Location = new Point(50, 260);
            btnCopyToProgram.Name = "btnCopyToProgram";
            btnCopyToProgram.Size = new Size(150, 40);
            btnCopyToProgram.TabIndex = 1;
            btnCopyToProgram.Text = "<=";
            btnCopyToProgram.UseVisualStyleBackColor = true;
            btnCopyToProgram.Click += btnCopyToProgram_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 600);
            Controls.Add(panelCenter);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Генератор текстов (Практическая 7)";
        }

     

        private Panel panelLeft;
        private Panel panelRight;
        private Panel panelCenter;
        private Label lblProgramBuffer;
        private TextBox txtProgram;
        private Label lblLinesCount;
        private TextBox txtLinesCount;
        private Button btnGenerate;
        private Button btnClearProgram;
        private Label lblFileBuffer;
        private TextBox txtFile;
        private Button btnLoadFile;
        private Button btnSaveFile;
        private Button btnClearFile;
        private Button btnCopyToFile;
        private Button btnCopyToProgram;
    }
}