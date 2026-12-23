namespace VSDB_App
{
    partial class MachineDeleteForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false</param>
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
            this.sourceTitleLabel = new System.Windows.Forms.Label();
            this.sourceInfoLabel = new System.Windows.Forms.Label();
            this.targetLabel = new System.Windows.Forms.Label();
            this.targetComboBox = new System.Windows.Forms.ComboBox();
            this.targetInfoLabel = new System.Windows.Forms.Label();
            this.warningLabel = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // sourceTitleLabel
            // 
            this.sourceTitleLabel.AutoSize = true;
            this.sourceTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.sourceTitleLabel.Location = new System.Drawing.Point(16, 14);
            this.sourceTitleLabel.Name = "sourceTitleLabel";
            this.sourceTitleLabel.Size = new System.Drawing.Size(150, 20);
            this.sourceTitleLabel.TabIndex = 0;
            this.sourceTitleLabel.Text = "Удаление ЭВМ";
            // 
            // sourceInfoLabel
            // 
            this.sourceInfoLabel.Location = new System.Drawing.Point(18, 42);
            this.sourceInfoLabel.Name = "sourceInfoLabel";
            this.sourceInfoLabel.Size = new System.Drawing.Size(584, 90);
            this.sourceInfoLabel.TabIndex = 1;
            this.sourceInfoLabel.Text = "Сведения об ЭВМ";
            // 
            // targetLabel
            // 
            this.targetLabel.AutoSize = true;
            this.targetLabel.Location = new System.Drawing.Point(18, 142);
            this.targetLabel.Name = "targetLabel";
            this.targetLabel.Size = new System.Drawing.Size(190, 16);
            this.targetLabel.TabIndex = 2;
            this.targetLabel.Text = "Целевая ЭВМ для переноса:";
            // 
            // targetComboBox
            // 
            this.targetComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.targetComboBox.FormattingEnabled = true;
            this.targetComboBox.Location = new System.Drawing.Point(18, 164);
            this.targetComboBox.Name = "targetComboBox";
            this.targetComboBox.Size = new System.Drawing.Size(584, 24);
            this.targetComboBox.TabIndex = 3;
            this.targetComboBox.SelectedIndexChanged += new System.EventHandler(this.targetComboBox_SelectedIndexChanged);
            // 
            // targetInfoLabel
            // 
            this.targetInfoLabel.ForeColor = System.Drawing.Color.DimGray;
            this.targetInfoLabel.Location = new System.Drawing.Point(18, 198);
            this.targetInfoLabel.Name = "targetInfoLabel";
            this.targetInfoLabel.Size = new System.Drawing.Size(584, 43);
            this.targetInfoLabel.TabIndex = 4;
            this.targetInfoLabel.Text = "Выберите целевую ЭВМ.";
            // 
            // warningLabel
            // 
            this.warningLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.warningLabel.Location = new System.Drawing.Point(18, 248);
            this.warningLabel.Name = "warningLabel";
            this.warningLabel.Size = new System.Drawing.Size(584, 36);
            this.warningLabel.TabIndex = 5;
            this.warningLabel.Text = "Будут удалены запись ЭВМ, её конфигурация и связи с сотрудниками.";
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(367, 300);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(115, 30);
            this.deleteButton.TabIndex = 6;
            this.deleteButton.Text = "Удалить ЭВМ";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(492, 300);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(110, 30);
            this.cancelButton.TabIndex = 7;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // MachineDeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(620, 346);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.warningLabel);
            this.Controls.Add(this.targetInfoLabel);
            this.Controls.Add(this.targetComboBox);
            this.Controls.Add(this.targetLabel);
            this.Controls.Add(this.sourceInfoLabel);
            this.Controls.Add(this.sourceTitleLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MachineDeleteForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Удаление ЭВМ";
            this.Load += new System.EventHandler(this.MachineDeleteForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label sourceTitleLabel;
        private System.Windows.Forms.Label sourceInfoLabel;
        private System.Windows.Forms.Label targetLabel;
        private System.Windows.Forms.ComboBox targetComboBox;
        private System.Windows.Forms.Label targetInfoLabel;
        private System.Windows.Forms.Label warningLabel;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
