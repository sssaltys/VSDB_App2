namespace VSDB_App
{
    partial class RentForm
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
            this.tariffLabel = new System.Windows.Forms.Label();
            this.periodLabel = new System.Windows.Forms.Label();
            this.dnsLabel = new System.Windows.Forms.Label();
            this.dnsTextBox = new System.Windows.Forms.TextBox();
            this.osLabel = new System.Windows.Forms.Label();
            this.osComboBox = new System.Windows.Forms.ComboBox();
            this.coresLabel = new System.Windows.Forms.Label();
            this.coresInput = new System.Windows.Forms.NumericUpDown();
            this.ramLabel = new System.Windows.Forms.Label();
            this.ramInput = new System.Windows.Forms.NumericUpDown();
            this.diskLabel = new System.Windows.Forms.Label();
            this.diskInput = new System.Windows.Forms.NumericUpDown();
            this.machineInfoLabel = new System.Windows.Forms.Label();
            this.rentButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.coresInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ramInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.diskInput)).BeginInit();
            this.SuspendLayout();
            // 
            // tariffLabel
            // 
            this.tariffLabel.AutoSize = true;
            this.tariffLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tariffLabel.Location = new System.Drawing.Point(16, 14);
            this.tariffLabel.Name = "tariffLabel";
            this.tariffLabel.Size = new System.Drawing.Size(65, 20);
            this.tariffLabel.TabIndex = 0;
            this.tariffLabel.Text = "Тариф";
            // 
            // periodLabel
            // 
            this.periodLabel.AutoSize = true;
            this.periodLabel.ForeColor = System.Drawing.Color.DimGray;
            this.periodLabel.Location = new System.Drawing.Point(16, 42);
            this.periodLabel.Name = "periodLabel";
            this.periodLabel.Size = new System.Drawing.Size(58, 16);
            this.periodLabel.TabIndex = 1;
            this.periodLabel.Text = "Период";
            // 
            // dnsLabel
            // 
            this.dnsLabel.AutoSize = true;
            this.dnsLabel.Location = new System.Drawing.Point(18, 82);
            this.dnsLabel.Name = "dnsLabel";
            this.dnsLabel.Size = new System.Drawing.Size(68, 16);
            this.dnsLabel.TabIndex = 6;
            this.dnsLabel.Text = "DNS-имя:";
            // 
            // dnsTextBox
            // 
            this.dnsTextBox.Location = new System.Drawing.Point(201, 77);
            this.dnsTextBox.MaxLength = 100;
            this.dnsTextBox.Name = "dnsTextBox";
            this.dnsTextBox.Size = new System.Drawing.Size(330, 22);
            this.dnsTextBox.TabIndex = 7;
            // 
            // osLabel
            // 
            this.osLabel.AutoSize = true;
            this.osLabel.Location = new System.Drawing.Point(18, 114);
            this.osLabel.Name = "osLabel";
            this.osLabel.Size = new System.Drawing.Size(165, 16);
            this.osLabel.TabIndex = 8;
            this.osLabel.Text = "Операционная система:";
            // 
            // osComboBox
            // 
            this.osComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.osComboBox.FormattingEnabled = true;
            this.osComboBox.Location = new System.Drawing.Point(201, 109);
            this.osComboBox.Name = "osComboBox";
            this.osComboBox.Size = new System.Drawing.Size(330, 24);
            this.osComboBox.TabIndex = 9;
            // 
            // coresLabel
            // 
            this.coresLabel.AutoSize = true;
            this.coresLabel.Location = new System.Drawing.Point(18, 146);
            this.coresLabel.Name = "coresLabel";
            this.coresLabel.Size = new System.Drawing.Size(70, 16);
            this.coresLabel.TabIndex = 10;
            this.coresLabel.Text = "Ядра, шт.:";
            // 
            // coresInput
            // 
            this.coresInput.Location = new System.Drawing.Point(201, 141);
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
            this.ramLabel.Location = new System.Drawing.Point(18, 178);
            this.ramLabel.Name = "ramLabel";
            this.ramLabel.Size = new System.Drawing.Size(61, 16);
            this.ramLabel.TabIndex = 12;
            this.ramLabel.Text = "ОЗУ, ГБ:";
            // 
            // ramInput
            // 
            this.ramInput.Location = new System.Drawing.Point(201, 173);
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
            // diskLabel
            // 
            this.diskLabel.AutoSize = true;
            this.diskLabel.Location = new System.Drawing.Point(18, 210);
            this.diskLabel.Name = "diskLabel";
            this.diskLabel.Size = new System.Drawing.Size(64, 16);
            this.diskLabel.TabIndex = 14;
            this.diskLabel.Text = "Диск, ГБ:";
            // 
            // diskInput
            // 
            this.diskInput.Location = new System.Drawing.Point(201, 205);
            this.diskInput.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.diskInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.diskInput.Name = "diskInput";
            this.diskInput.Size = new System.Drawing.Size(100, 22);
            this.diskInput.TabIndex = 15;
            this.diskInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // machineInfoLabel
            // 
            this.machineInfoLabel.ForeColor = System.Drawing.Color.DimGray;
            this.machineInfoLabel.Location = new System.Drawing.Point(150, 305);
            this.machineInfoLabel.Name = "machineInfoLabel";
            this.machineInfoLabel.Size = new System.Drawing.Size(330, 40);
            this.machineInfoLabel.TabIndex = 16;
            // 
            // rentButton
            // 
            this.rentButton.Location = new System.Drawing.Point(316, 244);
            this.rentButton.Name = "rentButton";
            this.rentButton.Size = new System.Drawing.Size(105, 30);
            this.rentButton.TabIndex = 17;
            this.rentButton.Text = "Арендовать";
            this.rentButton.UseVisualStyleBackColor = true;
            this.rentButton.Click += new System.EventHandler(this.rentButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(431, 244);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(100, 30);
            this.cancelButton.TabIndex = 18;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // RentForm
            // 
            this.AcceptButton = this.rentButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(553, 297);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.rentButton);
            this.Controls.Add(this.machineInfoLabel);
            this.Controls.Add(this.diskInput);
            this.Controls.Add(this.diskLabel);
            this.Controls.Add(this.ramInput);
            this.Controls.Add(this.ramLabel);
            this.Controls.Add(this.coresInput);
            this.Controls.Add(this.coresLabel);
            this.Controls.Add(this.osComboBox);
            this.Controls.Add(this.osLabel);
            this.Controls.Add(this.dnsTextBox);
            this.Controls.Add(this.dnsLabel);
            this.Controls.Add(this.periodLabel);
            this.Controls.Add(this.tariffLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RentForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Аренда сервера";
            this.Load += new System.EventHandler(this.RentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.coresInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ramInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.diskInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label tariffLabel;
        private System.Windows.Forms.Label periodLabel;
        private System.Windows.Forms.Label dnsLabel;
        private System.Windows.Forms.TextBox dnsTextBox;
        private System.Windows.Forms.Label osLabel;
        private System.Windows.Forms.ComboBox osComboBox;
        private System.Windows.Forms.Label coresLabel;
        private System.Windows.Forms.NumericUpDown coresInput;
        private System.Windows.Forms.Label ramLabel;
        private System.Windows.Forms.NumericUpDown ramInput;
        private System.Windows.Forms.Label diskLabel;
        private System.Windows.Forms.NumericUpDown diskInput;
        private System.Windows.Forms.Label machineInfoLabel;
        private System.Windows.Forms.Button rentButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
