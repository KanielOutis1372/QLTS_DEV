using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using DataDynamics.ActiveReports;
using System.Drawing.Printing;
using System.Collections.Generic;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Reports.TienIch;


namespace TNG_TaiSan.QuanLyKho.QR
{	
	public class frmPreviewForm : System.Windows.Forms.Form
    {
		private System.Windows.Forms.PrintDialog printDialog;
        public DataDynamics.ActiveReports.Viewer.Viewer arViewer;
        private IContainer components;
        public bool bPrint = false;
        public bool isInQR = false;
        public List<ThongTinTaiSan> list = new List<ThongTinTaiSan>();
        private Button btnExport;
        public int idLanIn = 0;
        public frmPreviewForm(DataDynamics.ActiveReports.Document.Document doc)
		{			
			InitializeComponent();			
			arViewer.Document = doc;            
		}
	
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.arViewer = new DataDynamics.ActiveReports.Viewer.Viewer();
            this.printDialog = new System.Windows.Forms.PrintDialog();
            this.btnExport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // arViewer
            // 
            this.arViewer.BackColor = System.Drawing.SystemColors.Control;
            this.arViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.arViewer.Document = new DataDynamics.ActiveReports.Document.Document("ARNet Document");
            this.arViewer.Location = new System.Drawing.Point(0, 0);
            this.arViewer.Name = "arViewer";
            this.arViewer.ReportViewer.AllowSplitter = false;
            this.arViewer.ReportViewer.BackColor = System.Drawing.SystemColors.Control;
            this.arViewer.ReportViewer.CurrentPage = 0;
            this.arViewer.ReportViewer.MultiplePageCols = 3;
            this.arViewer.ReportViewer.MultiplePageRows = 2;
            this.arViewer.ReportViewer.RulerVisible = false;
            this.arViewer.ReportViewer.ViewType = DataDynamics.ActiveReports.Viewer.ViewType.Normal;
            this.arViewer.Size = new System.Drawing.Size(1074, 661);
            this.arViewer.TabIndex = 0;
            this.arViewer.TableOfContents.Text = "Contents";
            this.arViewer.TableOfContents.Width = 200;
            this.arViewer.TabTitleLength = 35;
            this.arViewer.Toolbar.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.arViewer.ToolClick += new DataDynamics.ActiveReports.Toolbar.ToolClickEventHandler(this.arViewer_ToolClick);
            // 
            // btnExport
            // 
            this.btnExport.Image = global::TNG_TaiSan.Properties.Resources.ico_Upload1;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Location = new System.Drawing.Point(689, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(93, 23);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Export PDF";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // frmPreviewForm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1074, 661);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.arViewer);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmPreviewForm";
            this.ShowIcon = false;
            this.Text = "In Báo cáo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmPreviewForm_Load);
            this.ResumeLayout(false);

		}
		#endregion

		private void frmPreviewForm_Load(object sender, System.EventArgs e)
		{
            
		}

		private void arViewer_ToolClick(object sender, DataDynamics.ActiveReports.Toolbar.ToolClickEventArgs e)
		{
			try
			{
				switch(e.Tool.Id)
				{					
					case 5003:
						this.Dispose();
						break;
                    case 2:
                        miPrinterSetup_Click();
                        /// update trạng thái đã in cho tài sản
                        if (isInQR == true)
                        {
                            clsTaiSan cls = new clsTaiSan();
                            foreach (var item in list)
                            {
                                int ID_TaiSan = item.ID_TaiSan;
                                DateTime NgayIn = DateTime.Now;
                                string NguoiIn = GlobalModuls.Global.glbUName;
                                bool DaIn = true;
                                cls.UpdateDaIn(idLanIn, ID_TaiSan, DaIn);
                            }
                        }
                        break;      
				}
			}
			catch(Exception exp)
			{
				MessageBox.Show(exp.ToString());
			}
		}

        private void miPrinterSetup_Click()
        {
            if (this.arViewer.Document != null)
            {
                this.arViewer.Document.Printer.BeginPrint += new PrintEventHandler(PrintDocument_BeginPrint);
            }
        }

        private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            //PrintDocument doc = sender as PrintDocument;
            //string printerName = doc.PrinterSettings.PrinterName;
            // ... your code
            bPrint = true;             
        }
			
        //private void miPrinterSetup_Click(object sender, System.EventArgs e)
        //{
        //    if (this.arViewer.Document != null)
        //    {
        //        this.printDialog.Document = this.arViewer.Document.Printer;
        //        printDialog.ShowDialog(this);

        //        if (printDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        //        {
        //            MessageBox.Show("OK");
        //        }
        //    }
        //}
	
		private void menuItem3_Click(object sender, System.EventArgs e)
		{
			this.Dispose();
		}

        private void btnExport_Click(object sender, EventArgs e)
        {
            var view = new ExportForm(arViewer.Document).ShowDialog();
        }      
	}
}
