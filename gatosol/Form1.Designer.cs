using System.Windows.Forms;

namespace gatosol
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBoxMode;
        private Button buttonRestart;
        private Label labelStatus;
        private Button btn00;
        private Button btn01;
        private Button btn02;
        private Button btn10;
        private Button btn11;
        private Button btn12;
        private Button btn20;
        private Button btn21;
        private Button btn22;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.btn00 = new Button();
            this.btn01 = new Button();
            this.btn02 = new Button();
            this.btn10 = new Button();
            this.btn11 = new Button();
            this.btn12 = new Button();
            this.btn20 = new Button();
            this.btn21 = new Button();
            this.btn22 = new Button();
            this.comboBoxMode = new ComboBox();
            this.buttonRestart = new Button();
            this.labelStatus = new Label();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 48);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Size = new System.Drawing.Size(360, 360);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn00
            // 
            this.btn00.Dock = DockStyle.Fill;
            this.btn00.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn00.Margin = new Padding(5);
            this.btn00.Name = "btn00";
            this.btn00.Tag = "0,0";
            this.btn00.Text = "";
            this.btn00.UseVisualStyleBackColor = true;
            this.btn00.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn00, 0, 0);
            // 
            // btn01
            // 
            this.btn01.Dock = DockStyle.Fill;
            this.btn01.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn01.Margin = new Padding(5);
            this.btn01.Name = "btn01";
            this.btn01.Tag = "0,1";
            this.btn01.Text = "";
            this.btn01.UseVisualStyleBackColor = true;
            this.btn01.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn01, 1, 0);
            // 
            // btn02
            // 
            this.btn02.Dock = DockStyle.Fill;
            this.btn02.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn02.Margin = new Padding(5);
            this.btn02.Name = "btn02";
            this.btn02.Tag = "0,2";
            this.btn02.Text = "";
            this.btn02.UseVisualStyleBackColor = true;
            this.btn02.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn02, 2, 0);
            // 
            // btn10
            // 
            this.btn10.Dock = DockStyle.Fill;
            this.btn10.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn10.Margin = new Padding(5);
            this.btn10.Name = "btn10";
            this.btn10.Tag = "1,0";
            this.btn10.Text = "";
            this.btn10.UseVisualStyleBackColor = true;
            this.btn10.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn10, 0, 1);
            // 
            // btn11
            // 
            this.btn11.Dock = DockStyle.Fill;
            this.btn11.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn11.Margin = new Padding(5);
            this.btn11.Name = "btn11";
            this.btn11.Tag = "1,1";
            this.btn11.Text = "";
            this.btn11.UseVisualStyleBackColor = true;
            this.btn11.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn11, 1, 1);
            // 
            // btn12
            // 
            this.btn12.Dock = DockStyle.Fill;
            this.btn12.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn12.Margin = new Padding(5);
            this.btn12.Name = "btn12";
            this.btn12.Tag = "1,2";
            this.btn12.Text = "";
            this.btn12.UseVisualStyleBackColor = true;
            this.btn12.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn12, 2, 1);
            // 
            // btn20
            // 
            this.btn20.Dock = DockStyle.Fill;
            this.btn20.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn20.Margin = new Padding(5);
            this.btn20.Name = "btn20";
            this.btn20.Tag = "2,0";
            this.btn20.Text = "";
            this.btn20.UseVisualStyleBackColor = true;
            this.btn20.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn20, 0, 2);
            // 
            // btn21
            // 
            this.btn21.Dock = DockStyle.Fill;
            this.btn21.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn21.Margin = new Padding(5);
            this.btn21.Name = "btn21";
            this.btn21.Tag = "2,1";
            this.btn21.Text = "";
            this.btn21.UseVisualStyleBackColor = true;
            this.btn21.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn21, 1, 2);
            // 
            // btn22
            // 
            this.btn22.Dock = DockStyle.Fill;
            this.btn22.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn22.Margin = new Padding(5);
            this.btn22.Name = "btn22";
            this.btn22.Tag = "2,2";
            this.btn22.Text = "";
            this.btn22.UseVisualStyleBackColor = true;
            this.btn22.Click += new System.EventHandler(this.Cell_Click);
            this.tableLayoutPanel1.Controls.Add(this.btn22, 2, 2);
            // 
            // comboBoxMode
            // 
            this.comboBoxMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxMode.FormattingEnabled = true;
            this.comboBoxMode.Items.AddRange(new object[] {
            "Dos jugadores",
            "IA"});
            this.comboBoxMode.Location = new System.Drawing.Point(12, 12);
            this.comboBoxMode.Name = "comboBoxMode";
            this.comboBoxMode.Size = new System.Drawing.Size(150, 23);
            this.comboBoxMode.TabIndex = 1;
            this.comboBoxMode.SelectedIndex = 0;
            this.comboBoxMode.SelectedIndexChanged += new System.EventHandler(this.comboBoxMode_SelectedIndexChanged);
            // 
            // buttonRestart
            // 
            this.buttonRestart.Location = new System.Drawing.Point(272, 12);
            this.buttonRestart.Name = "buttonRestart";
            this.buttonRestart.Size = new System.Drawing.Size(100, 25);
            this.buttonRestart.TabIndex = 2;
            this.buttonRestart.Text = "Reiniciar";
            this.buttonRestart.UseVisualStyleBackColor = true;
            this.buttonRestart.Click += new System.EventHandler(this.buttonRestart_Click);
            // 
            // labelStatus
            // 
            this.labelStatus.Location = new System.Drawing.Point(180, 12);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(86, 25);
            this.labelStatus.TabIndex = 3;
            this.labelStatus.Text = "Turno: X";
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(384, 421);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonRestart);
            this.Controls.Add(this.comboBoxMode);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Gato";
            this.ResumeLayout(false);

        }

        #endregion
    }
}

