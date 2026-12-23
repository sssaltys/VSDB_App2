namespace VSDB_App
{
    partial class ServerEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.serverTitleLabel = new System.Windows.Forms.Label();
            this.serverSubtitleLabel = new System.Windows.Forms.Label();
            this.tariffLabel = new System.Windows.Forms.Label();
            this.tariffComboBox = new System.Windows.Forms.ComboBox();
            this.dnsLabel = new System.Windows.Forms.Label();
            this.dnsTextBox = new System.Windows.Forms.TextBox();
            this.osLabel = new System.Windows.Forms.Label();
            this.osComboBox = new System.Windows.Forms.ComboBox();
            this.machineLabel = new System.Windows.Forms.Label();
            this.machineComboBox = new System.Windows.Forms.ComboBox();
            this.coresLabel = new System.Windows.Forms.Label();
            this.coresInput = new System.Windows.Forms.NumericUpDown();
            this.ramLabel = new System.Windows.Forms.Label();
            this.ramInput = new System.Windows.Forms.NumericUpDown();
            this.memoryLabel = new System.Windows.Forms.Label();
            this.memoryInput = new System.Windows.Forms.NumericUpDown();
            this.statusLabel = new System.Windows.Forms.Label();
            this.statusComboBox = new System.Windows.Forms.ComboBox();
            this.machineInfoLabel = new System.Windows.Forms.Label();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.coresInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ramInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoryInput)).BeginInit();
            this.SuspendLayout();
            // 
            // serverTitleLabel
            // 
            this.serverTitleLabel.AutoSize = true;
            this.serverTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.serverTitleLabel.Location = new System.Drawing.Point(16, 14);
            this.serverTitleLabel.Name = "serverTitleLabel";
            this.serverTitleLabel.Size = new System.Drawing.Size(156, 20);
            this.serverTitleLabel.TabIndex = 0;
            this.serverTitleLabel.Text = "Изменение сервера";
            // 
            // serverSubtitleLabel
            // 
            this.serverSubtitleLabel.AutoSize = true;
            this.serverSubtitleLabel.ForeColor = System.Drawing.Color.DimGray;
            this.serverSubtitleLabel.Location = new System.Drawing.Point(16, 42);
            this.serverSubtitleLabel.Name = "serverSubtitleLabel";
            this.serverSubtitleLabel.Size = new System.Drawing.Size(160, 16);
            this.serverSubtitleLabel.TabIndex = 1;
            this.serverSubtitleLabel.Text = "Текущая машина: -";
            // 
            // tariffLabel
            // 
            this.tariffLabel.AutoSize = true;
            this.tariffLabel.Location = new System.Drawing.Point(18, 82);
            this.tariffLabel.Name = "tariffLabel";
            this.tariffLabel.Size = new System.Drawing.Size(53, 16);
            this.tariffLabel.TabIndex = 2;
            this.tariffLabel.Text = "Тариф:";
            // 
            // tariffComboBox
            // 
            this.tariffComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tariffComboBox.FormattingEnabled = true;
            this.tariffComboBox.Location = new System.Drawing.Point(201, 77);
            this.tariffComboBox.Name = "tariffComboBox";
            this.tariffComboBox.Size = new System.Drawing.Size(340, 24);
            this.tariffComboBox.TabIndex = 3;
            // 
            // dnsLabel
            // 
            this.dnsLabel.AutoSize = true;
            this.dnsLabel.Location = new System.Drawing.Point(18, 114);
            this.dnsLabel.Name = "dnsLabel";
            this.dnsLabel.Size = new System.Drawing.Size(68, 16);
            this.dnsLabel.TabIndex = 4;
            this.dnsLabel.Text = "DNS-имя:";
            // 
            // dnsTextBox
            // 
            this.dnsTextBox.Location = new System.Drawing.Point(201, 109);
            this.dnsTextBox.MaxLength = 200;
            this.dnsTextBox.Name = "dnsTextBox";
            this.dnsTextBox.Size = new System.Drawing.Size(340, 22);
            this.dnsTextBox.TabIndex = 5;
            // 
            // osLabel
            // 
            this.osLabel.AutoSize = true;
            this.osLabel.Location = new System.Drawing.Point(18, 146);
            this.osLabel.Name = "osLabel";
            this.osLabel.Size = new System.Drawing.Size(165, 16);
            this.osLabel.TabIndex = 6;
            this.osLabel.Text = "Операционная система:";
            // 
            // osComboBox
            // 
            this.osComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.osComboBox.FormattingEnabled = true;
            this.osComboBox.Location = new System.Drawing.Point(201, 141);
            this.osComboBox.Name = "osComboBox";
            this.osComboBox.Size = new System.Drawing.Size(340, 24);
            this.osComboBox.TabIndex = 7;
            // 
            // machineLabel
            // 
            this.machineLabel.AutoSize = true;
            this.machineLabel.Location = new System.Drawing.Point(18, 178);
            this.machineLabel.Name = "machineLabel";
            this.machineLabel.Size = new System.Drawing.Size(65, 16);
            this.machineLabel.TabIndex = 8;
            this.machineLabel.Text = "Машина:";
            // 
            // machineComboBox
            // 
            this.machineComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.machineComboBox.FormattingEnabled = true;
            this.machineComboBox.Location = new System.Drawing.Point(201, 173);
            this.machineComboBox.Name = "machineComboBox";
            this.machineComboBox.Size = new System.Drawing.Size(340, 24);
            this.machineComboBox.TabIndex = 9;
            this.machineComboBox.SelectedIndexChanged += new System.EventHandler(this.machineComboBox_SelectedIndexChanged);
            // 
            // coresLabel
            // 
            this.coresLabel.AutoSize = true;
            this.coresLabel.Location = new System.Drawing.Point(18, 210);
            this.coresLabel.Name = "coresLabel";
            this.coresLabel.Size = new System.Drawing.Size(70, 16);
            this.coresLabel.TabIndex = 10;
            this.coresLabel.Text = "Ядра, шт.:";
            // 
            // coresInput
            // 
            this.coresInput.Location = new System.Drawing.Point(201, 205);
            this.coresInput.Maximum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.coresInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.coresInput.Name = "coresInput";
            this.coresInput.Size = new System.Drawing.Size(100, 22);
            this.coresInput.TabIndex = 11;
            this.coresInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // ramLabel
            // 
            this.ramLabel.AutoSize = true;
            this.ramLabel.Location = new System.Drawing.Point(18, 242);
            this.ramLabel.Name = "ramLabel";
            this.ramLabel.Size = new System.Drawing.Size(61, 16);
            this.ramLabel.TabIndex = 12;
            this.ramLabel.Text = "ОЗУ, ГБ:";
            // 
            // ramInput
            // 
            this.ramInput.Location = new System.Drawing.Point(201, 237);
            this.ramInput.Maximum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.ramInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ramInput.Name = "ramInput";
            this.ramInput.Size = new System.Drawing.Size(100, 22);
            this.ramInput.TabIndex = 13;
            this.ramInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // memoryLabel
            // 
            this.memoryLabel.AutoSize = true;
            this.memoryLabel.Location = new System.Drawing.Point(18, 274);
            this.memoryLabel.Name = "memoryLabel";
            this.memoryLabel.Size = new System.Drawing.Size(81, 16);
            this.memoryLabel.TabIndex = 14;
            this.memoryLabel.Text = "Память, ГБ:";
            // 
            // memoryInput
            // 
            this.memoryInput.Location = new System.Drawing.Point(201, 269);
            this.memoryInput.Maximum = new decimal(new int[] {
            102400,
            0,
            0,
            0});
            this.memoryInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.memoryInput.Name = "memoryInput";
            this.memoryInput.Size = new System.Drawing.Size(100, 22);
            this.memoryInput.TabIndex = 15;
            this.memoryInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(18, 306);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 16);
            this.statusLabel.TabIndex = 16;
            this.statusLabel.Text = "Статус:";
            // 
            // statusComboBox
            // 
            this.statusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusComboBox.FormattingEnabled = true;
            this.statusComboBox.Location = new System.Drawing.Point(201, 301);
            this.statusComboBox.Name = "statusComboBox";
            this.statusComboBox.Size = new System.Drawing.Size(340, 24);
            this.statusComboBox.TabIndex = 17;
            // 
            // machineInfoLabel
            // 
            this.machineInfoLabel.ForeColor = System.Drawing.Color.DimGray;
            this.machineInfoLabel.Location = new System.Drawing.Point(18, 336);
            this.machineInfoLabel.Name = "machineInfoLabel";
            this.machineInfoLabel.Size = new System.Drawing.Size(523, 32);
            this.machineInfoLabel.TabIndex = 18;
            this.machineInfoLabel.Text = "Выберите машину для размещения сервера.";
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(326, 378);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(105, 30);
            this.saveButton.TabIndex = 19;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(441, 378);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(100, 30);
            this.cancelButton.TabIndex = 20;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // ServerEditForm
            // 
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(560, 424);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.machineInfoLabel);
            this.Controls.Add(this.statusComboBox);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.memoryInput);
            this.Controls.Add(this.memoryLabel);
            this.Controls.Add(this.ramInput);
            this.Controls.Add(this.ramLabel);
            this.Controls.Add(this.coresInput);
            this.Controls.Add(this.coresLabel);
            this.Controls.Add(this.machineComboBox);
            this.Controls.Add(this.machineLabel);
            this.Controls.Add(this.osComboBox);
            this.Controls.Add(this.osLabel);
            this.Controls.Add(this.dnsTextBox);
            this.Controls.Add(this.dnsLabel);
            this.Controls.Add(this.tariffComboBox);
            this.Controls.Add(this.tariffLabel);
            this.Controls.Add(this.serverSubtitleLabel);
            this.Controls.Add(this.serverTitleLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ServerEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Изменение сервера";
            this.Load += new System.EventHandler(this.ServerEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.coresInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ramInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoryInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label serverTitleLabel;
        private System.Windows.Forms.Label serverSubtitleLabel;
        private System.Windows.Forms.Label tariffLabel;
        private System.Windows.Forms.ComboBox tariffComboBox;
        private System.Windows.Forms.Label dnsLabel;
        private System.Windows.Forms.TextBox dnsTextBox;
        private System.Windows.Forms.Label osLabel;
        private System.Windows.Forms.ComboBox osComboBox;
        private System.Windows.Forms.Label machineLabel;
        private System.Windows.Forms.ComboBox machineComboBox;
        private System.Windows.Forms.Label coresLabel;
        private System.Windows.Forms.NumericUpDown coresInput;
        private System.Windows.Forms.Label ramLabel;
        private System.Windows.Forms.NumericUpDown ramInput;
        private System.Windows.Forms.Label memoryLabel;
        private System.Windows.Forms.NumericUpDown memoryInput;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ComboBox statusComboBox;
        private System.Windows.Forms.Label machineInfoLabel;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
