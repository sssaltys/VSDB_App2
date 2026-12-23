namespace VSDB_App
{
    partial class MachineEditForm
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
            this.machineTitleLabel = new System.Windows.Forms.Label();
            this.machineSubtitleLabel = new System.Windows.Forms.Label();
            this.modelLabel = new System.Windows.Forms.Label();
            this.modelTextBox = new System.Windows.Forms.TextBox();
            this.serialLabel = new System.Windows.Forms.Label();
            this.serialTextBox = new System.Windows.Forms.TextBox();
            this.standLabel = new System.Windows.Forms.Label();
            this.standComboBox = new System.Windows.Forms.ComboBox();
            this.positionLabel = new System.Windows.Forms.Label();
            this.positionInput = new System.Windows.Forms.NumericUpDown();
            this.dateLabel = new System.Windows.Forms.Label();
            this.dateManufacturePicker = new System.Windows.Forms.DateTimePicker();
            this.statusLabel = new System.Windows.Forms.Label();
            this.statusComboBox = new System.Windows.Forms.ComboBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.positionInput)).BeginInit();
            this.SuspendLayout();
            // 
            // machineTitleLabel
            // 
            this.machineTitleLabel.AutoSize = true;
            this.machineTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.machineTitleLabel.Location = new System.Drawing.Point(16, 14);
            this.machineTitleLabel.Name = "machineTitleLabel";
            this.machineTitleLabel.Size = new System.Drawing.Size(184, 20);
            this.machineTitleLabel.TabIndex = 0;
            this.machineTitleLabel.Text = "Изменение ЭВМ";
            // 
            // machineSubtitleLabel
            // 
            this.machineSubtitleLabel.AutoSize = true;
            this.machineSubtitleLabel.ForeColor = System.Drawing.Color.DimGray;
            this.machineSubtitleLabel.Location = new System.Drawing.Point(16, 42);
            this.machineSubtitleLabel.Name = "machineSubtitleLabel";
            this.machineSubtitleLabel.Size = new System.Drawing.Size(200, 16);
            this.machineSubtitleLabel.TabIndex = 1;
            this.machineSubtitleLabel.Text = "Текущие параметры";
            // 
            // modelLabel
            // 
            this.modelLabel.AutoSize = true;
            this.modelLabel.Location = new System.Drawing.Point(18, 82);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(61, 16);
            this.modelLabel.TabIndex = 2;
            this.modelLabel.Text = "Модель:";
            // 
            // modelTextBox
            // 
            this.modelTextBox.Location = new System.Drawing.Point(164, 77);
            this.modelTextBox.MaxLength = 200;
            this.modelTextBox.Name = "modelTextBox";
            this.modelTextBox.Size = new System.Drawing.Size(347, 22);
            this.modelTextBox.TabIndex = 3;
            // 
            // serialLabel
            // 
            this.serialLabel.AutoSize = true;
            this.serialLabel.Location = new System.Drawing.Point(18, 114);
            this.serialLabel.Name = "serialLabel";
            this.serialLabel.Size = new System.Drawing.Size(113, 16);
            this.serialLabel.TabIndex = 4;
            this.serialLabel.Text = "Серийный номер:";
            // 
            // serialTextBox
            // 
            this.serialTextBox.Location = new System.Drawing.Point(164, 109);
            this.serialTextBox.MaxLength = 200;
            this.serialTextBox.Name = "serialTextBox";
            this.serialTextBox.Size = new System.Drawing.Size(347, 22);
            this.serialTextBox.TabIndex = 5;
            // 
            // standLabel
            // 
            this.standLabel.AutoSize = true;
            this.standLabel.Location = new System.Drawing.Point(18, 146);
            this.standLabel.Name = "standLabel";
            this.standLabel.Size = new System.Drawing.Size(58, 16);
            this.standLabel.TabIndex = 6;
            this.standLabel.Text = "Стойка:";
            // 
            // standComboBox
            // 
            this.standComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.standComboBox.FormattingEnabled = true;
            this.standComboBox.Location = new System.Drawing.Point(164, 141);
            this.standComboBox.Name = "standComboBox";
            this.standComboBox.Size = new System.Drawing.Size(347, 24);
            this.standComboBox.TabIndex = 7;
            // 
            // positionLabel
            // 
            this.positionLabel.AutoSize = true;
            this.positionLabel.Location = new System.Drawing.Point(18, 178);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(70, 16);
            this.positionLabel.TabIndex = 8;
            this.positionLabel.Text = "Позиция:";
            // 
            // positionInput
            // 
            this.positionInput.Location = new System.Drawing.Point(164, 173);
            this.positionInput.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.positionInput.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.positionInput.Name = "positionInput";
            this.positionInput.Size = new System.Drawing.Size(100, 22);
            this.positionInput.TabIndex = 9;
            this.positionInput.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dateLabel
            // 
            this.dateLabel.AutoSize = true;
            this.dateLabel.Location = new System.Drawing.Point(18, 210);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(140, 16);
            this.dateLabel.TabIndex = 10;
            this.dateLabel.Text = "Дата производства:";
            // 
            // dateManufacturePicker
            // 
            this.dateManufacturePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateManufacturePicker.CustomFormat = "dd.MM.yyyy";
            this.dateManufacturePicker.Location = new System.Drawing.Point(164, 205);
            this.dateManufacturePicker.Name = "dateManufacturePicker";
            this.dateManufacturePicker.Size = new System.Drawing.Size(160, 22);
            this.dateManufacturePicker.TabIndex = 11;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(18, 242);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 16);
            this.statusLabel.TabIndex = 12;
            this.statusLabel.Text = "Статус:";
            // 
            // statusComboBox
            // 
            this.statusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusComboBox.FormattingEnabled = true;
            this.statusComboBox.Location = new System.Drawing.Point(164, 237);
            this.statusComboBox.Name = "statusComboBox";
            this.statusComboBox.Size = new System.Drawing.Size(160, 24);
            this.statusComboBox.TabIndex = 13;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(300, 278);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(105, 30);
            this.saveButton.TabIndex = 14;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(415, 278);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(100, 30);
            this.cancelButton.TabIndex = 15;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // MachineEditForm
            // 
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(531, 324);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.statusComboBox);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.dateManufacturePicker);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.positionInput);
            this.Controls.Add(this.positionLabel);
            this.Controls.Add(this.standComboBox);
            this.Controls.Add(this.standLabel);
            this.Controls.Add(this.serialTextBox);
            this.Controls.Add(this.serialLabel);
            this.Controls.Add(this.modelTextBox);
            this.Controls.Add(this.modelLabel);
            this.Controls.Add(this.machineSubtitleLabel);
            this.Controls.Add(this.machineTitleLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MachineEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Изменение ЭВМ";
            this.Load += new System.EventHandler(this.MachineEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.positionInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label machineTitleLabel;
        private System.Windows.Forms.Label machineSubtitleLabel;
        private System.Windows.Forms.Label modelLabel;
        private System.Windows.Forms.TextBox modelTextBox;
        private System.Windows.Forms.Label serialLabel;
        private System.Windows.Forms.TextBox serialTextBox;
        private System.Windows.Forms.Label standLabel;
        private System.Windows.Forms.ComboBox standComboBox;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.NumericUpDown positionInput;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.DateTimePicker dateManufacturePicker;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ComboBox statusComboBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
