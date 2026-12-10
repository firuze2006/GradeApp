
namespace GradeApp.UI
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

        private void InitializeComponent()
        {
            this.lblTelebe = new System.Windows.Forms.Label();
            this.lblFenn = new System.Windows.Forms.Label();
            this.lblQiymet = new System.Windows.Forms.Label();
            this.lblOrtaBal = new System.Windows.Forms.Label();
            this.cmbTelebe = new System.Windows.Forms.ComboBox();
            this.cmbFenn = new System.Windows.Forms.ComboBox();
            this.numQiymet = new System.Windows.Forms.NumericUpDown();
            this.btnElaveEt = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnOrtaBal = new System.Windows.Forms.Button();
            this.dgvQiymetler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numQiymet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQiymetler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTelebe
            // 
            this.lblTelebe.AutoSize = true;
            this.lblTelebe.Location = new System.Drawing.Point(12, 34);
            this.lblTelebe.Name = "lblTelebe";
            this.lblTelebe.Size = new System.Drawing.Size(51, 16);
            this.lblTelebe.TabIndex = 0;
            this.lblTelebe.Text = "Telebe";
            // 
            // lblFenn
            // 
            this.lblFenn.AutoSize = true;
            this.lblFenn.Location = new System.Drawing.Point(12, 98);
            this.lblFenn.Name = "lblFenn";
            this.lblFenn.Size = new System.Drawing.Size(37, 16);
            this.lblFenn.TabIndex = 1;
            this.lblFenn.Text = "Fenn";
            // 
            // lblQiymet
            // 
            this.lblQiymet.AutoSize = true;
            this.lblQiymet.Location = new System.Drawing.Point(12, 160);
            this.lblQiymet.Name = "lblQiymet";
            this.lblQiymet.Size = new System.Drawing.Size(49, 16);
            this.lblQiymet.TabIndex = 2;
            this.lblQiymet.Text = "Qiymet";
            // 
            // lblOrtaBal
            // 
            this.lblOrtaBal.AutoSize = true;
            this.lblOrtaBal.Location = new System.Drawing.Point(9, 344);
            this.lblOrtaBal.Name = "lblOrtaBal";
            this.lblOrtaBal.Size = new System.Drawing.Size(57, 16);
            this.lblOrtaBal.TabIndex = 3;
            this.lblOrtaBal.Text = "Orta bal:";
            // 
            // cmbTelebe
            // 
            this.cmbTelebe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTelebe.FormattingEnabled = true;
            this.cmbTelebe.Location = new System.Drawing.Point(115, 26);
            this.cmbTelebe.Name = "cmbTelebe";
            this.cmbTelebe.Size = new System.Drawing.Size(180, 24);
            this.cmbTelebe.TabIndex = 4;
            // 
            // cmbFenn
            // 
            this.cmbFenn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFenn.FormattingEnabled = true;
            this.cmbFenn.Location = new System.Drawing.Point(115, 90);
            this.cmbFenn.Name = "cmbFenn";
            this.cmbFenn.Size = new System.Drawing.Size(180, 24);
            this.cmbFenn.TabIndex = 5;
            this.cmbFenn.SelectedIndexChanged += new System.EventHandler(this.cmbFenn_SelectedIndexChanged);
            // 
            // numQiymet
            // 
            this.numQiymet.Location = new System.Drawing.Point(116, 154);
            this.numQiymet.Name = "numQiymet";
            this.numQiymet.Size = new System.Drawing.Size(179, 22);
            this.numQiymet.TabIndex = 6;
            // 
            // btnElaveEt
            // 
            this.btnElaveEt.Location = new System.Drawing.Point(12, 214);
            this.btnElaveEt.Name = "btnElaveEt";
            this.btnElaveEt.Size = new System.Drawing.Size(117, 42);
            this.btnElaveEt.TabIndex = 7;
            this.btnElaveEt.Text = "Elave et";
            this.btnElaveEt.UseVisualStyleBackColor = true;
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(161, 214);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(134, 42);
            this.btnYenile.TabIndex = 8;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(12, 272);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(117, 42);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            // 
            // btnOrtaBal
            // 
            this.btnOrtaBal.Location = new System.Drawing.Point(161, 272);
            this.btnOrtaBal.Name = "btnOrtaBal";
            this.btnOrtaBal.Size = new System.Drawing.Size(134, 42);
            this.btnOrtaBal.TabIndex = 10;
            this.btnOrtaBal.Text = "Orta bal";
            this.btnOrtaBal.UseVisualStyleBackColor = true;
            // 
            // dgvQiymetler
            // 
            this.dgvQiymetler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQiymetler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQiymetler.Location = new System.Drawing.Point(364, 26);
            this.dgvQiymetler.MultiSelect = false;
            this.dgvQiymetler.Name = "dgvQiymetler";
            this.dgvQiymetler.ReadOnly = true;
            this.dgvQiymetler.RowHeadersWidth = 51;
            this.dgvQiymetler.RowTemplate.Height = 24;
            this.dgvQiymetler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQiymetler.Size = new System.Drawing.Size(509, 256);
            this.dgvQiymetler.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(903, 450);
            this.Controls.Add(this.dgvQiymetler);
            this.Controls.Add(this.btnOrtaBal);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnElaveEt);
            this.Controls.Add(this.numQiymet);
            this.Controls.Add(this.cmbFenn);
            this.Controls.Add(this.cmbTelebe);
            this.Controls.Add(this.lblOrtaBal);
            this.Controls.Add(this.lblQiymet);
            this.Controls.Add(this.lblFenn);
            this.Controls.Add(this.lblTelebe);
            this.Name = "Form1";
            this.Text = "Qiymet Idareetme";
            ((System.ComponentModel.ISupportInitialize)(this.numQiymet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQiymetler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTelebe;
        private System.Windows.Forms.Label lblFenn;
        private System.Windows.Forms.Label lblQiymet;
        private System.Windows.Forms.Label lblOrtaBal;
        private System.Windows.Forms.ComboBox cmbTelebe;
        private System.Windows.Forms.ComboBox cmbFenn;
        private System.Windows.Forms.NumericUpDown numQiymet;
        private System.Windows.Forms.Button btnElaveEt;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnOrtaBal;
        private System.Windows.Forms.DataGridView dgvQiymetler;
    }
}
