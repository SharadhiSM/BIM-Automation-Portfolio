namespace MemberListPlugin
{
    partial class Form1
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
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.dataGridViewBeams = new System.Windows.Forms.DataGridView();
            this.comboPartType = new System.Windows.Forms.ComboBox();
            this.comboUnits = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboWeightUnits = new System.Windows.Forms.ComboBox();
            this.comboVolumeUnits = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboProfileFilter = new System.Windows.Forms.ComboBox();
            this.comboMaterialFilter = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numericMinLength = new System.Windows.Forms.NumericUpDown();
            this.numericMaxLength = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.checkApplyLengthFilter = new System.Windows.Forms.CheckBox();
            this.btnApplyLengthFilter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBeams)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMinLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMaxLength)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoad
            // 
            this.btnLoad.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnLoad.Location = new System.Drawing.Point(0, 105);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(347, 24);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "LOAD";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.Location = new System.Drawing.Point(348, 104);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(404, 27);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Export to CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click_1);
            // 
            // dataGridViewBeams
            // 
            this.dataGridViewBeams.AllowUserToOrderColumns = true;
            this.dataGridViewBeams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBeams.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridViewBeams.Location = new System.Drawing.Point(0, 135);
            this.dataGridViewBeams.Name = "dataGridViewBeams";
            this.dataGridViewBeams.Size = new System.Drawing.Size(764, 349);
            this.dataGridViewBeams.TabIndex = 3;
            this.dataGridViewBeams.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBeams_CellClick);
            this.dataGridViewBeams.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBeams_CellContentClick);
            // 
            // comboPartType
            // 
            this.comboPartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPartType.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboPartType.FormattingEnabled = true;
            this.comboPartType.Items.AddRange(new object[] {
            "ALL"});
            this.comboPartType.Location = new System.Drawing.Point(42, 25);
            this.comboPartType.Name = "comboPartType";
            this.comboPartType.Size = new System.Drawing.Size(147, 23);
            this.comboPartType.TabIndex = 0;
            this.comboPartType.SelectedIndexChanged += new System.EventHandler(this.comboPartType_SelectedIndexChanged);
            // 
            // comboUnits
            // 
            this.comboUnits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUnits.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboUnits.FormattingEnabled = true;
            this.comboUnits.Location = new System.Drawing.Point(348, 30);
            this.comboUnits.Name = "comboUnits";
            this.comboUnits.Size = new System.Drawing.Size(83, 21);
            this.comboUnits.TabIndex = 4;
            this.comboUnits.SelectedIndexChanged += new System.EventHandler(this.comboUnits_SelectedIndexChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(39, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Select objects";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(345, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "Select Units";
            // 
            // comboWeightUnits
            // 
            this.comboWeightUnits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboWeightUnits.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold);
            this.comboWeightUnits.FormattingEnabled = true;
            this.comboWeightUnits.Location = new System.Drawing.Point(348, 53);
            this.comboWeightUnits.Name = "comboWeightUnits";
            this.comboWeightUnits.Size = new System.Drawing.Size(83, 21);
            this.comboWeightUnits.TabIndex = 7;
            this.comboWeightUnits.SelectedIndexChanged += new System.EventHandler(this.comboWeightUnits_SelectedIndexChanged);
            // 
            // comboVolumeUnits
            // 
            this.comboVolumeUnits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboVolumeUnits.FormattingEnabled = true;
            this.comboVolumeUnits.Location = new System.Drawing.Point(348, 76);
            this.comboVolumeUnits.Name = "comboVolumeUnits";
            this.comboVolumeUnits.Size = new System.Drawing.Size(83, 21);
            this.comboVolumeUnits.TabIndex = 8;
            this.comboVolumeUnits.SelectedIndexChanged += new System.EventHandler(this.comboVolumeUnits_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(39, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "Filter by Profile";
            // 
            // comboProfileFilter
            // 
            this.comboProfileFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProfileFilter.FormattingEnabled = true;
            this.comboProfileFilter.Location = new System.Drawing.Point(42, 73);
            this.comboProfileFilter.Name = "comboProfileFilter";
            this.comboProfileFilter.Size = new System.Drawing.Size(121, 21);
            this.comboProfileFilter.TabIndex = 10;
            // 
            // comboMaterialFilter
            // 
            this.comboMaterialFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMaterialFilter.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.comboMaterialFilter.FormattingEnabled = true;
            this.comboMaterialFilter.Location = new System.Drawing.Point(210, 73);
            this.comboMaterialFilter.Name = "comboMaterialFilter";
            this.comboMaterialFilter.Size = new System.Drawing.Size(121, 23);
            this.comboMaterialFilter.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(207, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Filter by Material";
            // 
            // numericMinLength
            // 
            this.numericMinLength.DecimalPlaces = 2;
            this.numericMinLength.Enabled = false;
            this.numericMinLength.Location = new System.Drawing.Point(514, 31);
            this.numericMinLength.Maximum = new decimal(new int[] {
            1410065408,
            2,
            0,
            0});
            this.numericMinLength.Name = "numericMinLength";
            this.numericMinLength.Size = new System.Drawing.Size(120, 20);
            this.numericMinLength.TabIndex = 14;
            // 
            // numericMaxLength
            // 
            this.numericMaxLength.DecimalPlaces = 2;
            this.numericMaxLength.Enabled = false;
            this.numericMaxLength.Location = new System.Drawing.Point(514, 54);
            this.numericMaxLength.Maximum = new decimal(new int[] {
            1410065408,
            2,
            0,
            0});
            this.numericMaxLength.Name = "numericMaxLength";
            this.numericMaxLength.Size = new System.Drawing.Size(120, 20);
            this.numericMaxLength.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(473, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 15);
            this.label6.TabIndex = 16;
            this.label6.Text = "Min.:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(473, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 15);
            this.label7.TabIndex = 16;
            this.label7.Text = "Max.:";
            // 
            // checkApplyLengthFilter
            // 
            this.checkApplyLengthFilter.AutoSize = true;
            this.checkApplyLengthFilter.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.checkApplyLengthFilter.Location = new System.Drawing.Point(476, 6);
            this.checkApplyLengthFilter.Name = "checkApplyLengthFilter";
            this.checkApplyLengthFilter.Size = new System.Drawing.Size(166, 19);
            this.checkApplyLengthFilter.TabIndex = 17;
            this.checkApplyLengthFilter.Text = "Apply Length Range Filter";
            this.checkApplyLengthFilter.UseVisualStyleBackColor = true;
            this.checkApplyLengthFilter.CheckedChanged += new System.EventHandler(this.checkApplyLengthFilter_CheckedChanged);
            // 
            // btnApplyLengthFilter
            // 
            this.btnApplyLengthFilter.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnApplyLengthFilter.Location = new System.Drawing.Point(514, 76);
            this.btnApplyLengthFilter.Name = "btnApplyLengthFilter";
            this.btnApplyLengthFilter.Size = new System.Drawing.Size(120, 23);
            this.btnApplyLengthFilter.TabIndex = 18;
            this.btnApplyLengthFilter.Text = "Apply Filter";
            this.btnApplyLengthFilter.UseVisualStyleBackColor = true;
            this.btnApplyLengthFilter.Click += new System.EventHandler(this.btnApplyLengthFilter_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 484);
            this.Controls.Add(this.btnApplyLengthFilter);
            this.Controls.Add(this.checkApplyLengthFilter);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numericMaxLength);
            this.Controls.Add(this.numericMinLength);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboMaterialFilter);
            this.Controls.Add(this.comboProfileFilter);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboVolumeUnits);
            this.Controls.Add(this.comboWeightUnits);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboUnits);
            this.Controls.Add(this.dataGridViewBeams);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.comboPartType);
            this.Name = "Form1";
            this.Text = "MEMBER LIST PLUGIN";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBeams)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMinLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMaxLength)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridView dataGridViewBeams;
        private System.Windows.Forms.ComboBox comboPartType;
        private System.Windows.Forms.ComboBox comboUnits;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboWeightUnits;
        private System.Windows.Forms.ComboBox comboVolumeUnits;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboProfileFilter;
        private System.Windows.Forms.ComboBox comboMaterialFilter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericMinLength;
        private System.Windows.Forms.NumericUpDown numericMaxLength;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox checkApplyLengthFilter;
        private System.Windows.Forms.Button btnApplyLengthFilter;
    }
}