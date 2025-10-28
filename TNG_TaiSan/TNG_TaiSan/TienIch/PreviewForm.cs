using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using DataDynamics.ActiveReports;


namespace TNG_TaiSan.TienIch
{
	/// <summary>
	/// Summary description for PreviewForm.
	/// </summary>
	public class PreviewForm : System.Windows.Forms.Form
	{
		private System.Windows.Forms.MainMenu mainMenu1;
		private System.Windows.Forms.MenuItem miFile;
		private System.Windows.Forms.MenuItem miPrinterSetup;
		private System.Windows.Forms.PrintDialog printDialog;
		public DataDynamics.ActiveReports.Viewer.Viewer arViewer;
		private System.Windows.Forms.MenuItem menuItem1;
		private System.Windows.Forms.MenuItem menuItem2;
		private System.Windows.Forms.MenuItem miExport;
		private System.Windows.Forms.MenuItem miSaveDocument;
        private System.Windows.Forms.MenuItem menuItem3;
        private IContainer components;

		public PreviewForm(DataDynamics.ActiveReports.Document.Document doc, Form parentForm)
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();
			
			//this.MdiParent = parentForm;

			arViewer.Document = doc;
            //this.Text = doc.Name;
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.arViewer = new DataDynamics.ActiveReports.Viewer.Viewer();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.miFile = new System.Windows.Forms.MenuItem();
            this.miExport = new System.Windows.Forms.MenuItem();
            this.miSaveDocument = new System.Windows.Forms.MenuItem();
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.miPrinterSetup = new System.Windows.Forms.MenuItem();
            this.menuItem2 = new System.Windows.Forms.MenuItem();
            this.menuItem3 = new System.Windows.Forms.MenuItem();
            this.printDialog = new System.Windows.Forms.PrintDialog();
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
            this.arViewer.Size = new System.Drawing.Size(724, 661);
            this.arViewer.TabIndex = 0;
            this.arViewer.TableOfContents.Text = "Contents";
            this.arViewer.TableOfContents.Width = 200;
            this.arViewer.TabTitleLength = 35;
            this.arViewer.Toolbar.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.arViewer.ToolClick += new DataDynamics.ActiveReports.Toolbar.ToolClickEventHandler(this.arViewer_ToolClick);
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.miFile});
            // 
            // miFile
            // 
            this.miFile.Index = 0;
            this.miFile.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.miExport,
            this.miSaveDocument,
            this.menuItem1,
            this.miPrinterSetup,
            this.menuItem2,
            this.menuItem3});
            this.miFile.MergeType = System.Windows.Forms.MenuMerge.MergeItems;
            this.miFile.Text = "&File";
            this.miFile.Click += new System.EventHandler(this.miFile_Click);
            // 
            // miExport
            // 
            this.miExport.Index = 0;
            this.miExport.Text = "Export...";
            this.miExport.Click += new System.EventHandler(this.miExport_Click);
            // 
            // miSaveDocument
            // 
            this.miSaveDocument.Index = 1;
            this.miSaveDocument.Text = "Save...";
            this.miSaveDocument.Click += new System.EventHandler(this.miSaveDocument_Click);
            // 
            // menuItem1
            // 
            this.menuItem1.Index = 2;
            this.menuItem1.Text = "-";
            // 
            // miPrinterSetup
            // 
            this.miPrinterSetup.Index = 3;
            this.miPrinterSetup.Text = "Printer Setup...";
            this.miPrinterSetup.Click += new System.EventHandler(this.miPrinterSetup_Click);
            // 
            // menuItem2
            // 
            this.menuItem2.Index = 4;
            this.menuItem2.Text = "-";
            // 
            // menuItem3
            // 
            this.menuItem3.Index = 5;
            this.menuItem3.Text = "Ðóng báo cáo";
            this.menuItem3.Click += new System.EventHandler(this.menuItem3_Click);
            // 
            // PreviewForm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
            this.ClientSize = new System.Drawing.Size(724, 661);
            this.Controls.Add(this.arViewer);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Menu = this.mainMenu1;
            this.Name = "PreviewForm";
            this.Text = "In Báo cáo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.PreviewForm_Load);
            this.ResumeLayout(false);

		}
		#endregion

		private void PreviewForm_Load(object sender, System.EventArgs e)
		{
			arViewer.Toolbar.Tools[20].Visible=false;
			arViewer.Toolbar.Tools[19].Visible=false;
            arViewer.Toolbar.Tools[21].Visible = false;	
            arViewer.Toolbar.Tools[23].Visible = false;
            //Icon ico = new Icon(GetType().Module.Assembly.GetManifestResourceStream("DataDynamics.Samples.Resources.Save16x16.ico"));
            //arViewer.Toolbar.Images.Images.Add(ico);
            //ico = new Icon(GetType().Module.Assembly.GetManifestResourceStream("DataDynamics.Samples.Resources.Export16x16.ico"));
            //arViewer.Toolbar.Images.Images.Add(ico);
			//
			//			DataDynamics.ActiveReports.Toolbar.Button btn = new DataDynamics.ActiveReports.Toolbar.Button();
			//			//btn.ImageIndex = 12;	// new images were added to Toolbar.Images 
			//			btn.ButtonStyle = DataDynamics.ActiveReports.Toolbar.ButtonStyle.Icon;
			//			btn.Caption = "Save";
			//			btn.Id = 5001;	// unique identifier for the new tool
			//			btn.ToolTip = "Save Report Document";
			//			arViewer.Toolbar.Tools.Insert(1, (DataDynamics.ActiveReports.Toolbar.Tool) btn);
			//			
            DataDynamics.ActiveReports.Toolbar.Button btn;
            
            btn = new DataDynamics.ActiveReports.Toolbar.Button();
            btn.ButtonStyle = DataDynamics.ActiveReports.Toolbar.ButtonStyle.TextAndIcon;
            btn.Id = 6666;
            btn.ImageIndex = 2;
            btn.Caption = "Xuất file";
            btn.ToolTip = "Export";
            arViewer.Toolbar.Tools.Insert(24, (DataDynamics.ActiveReports.Toolbar.Tool)btn);

            //btn = new DataDynamics.ActiveReports.Toolbar.Button();
            //btn.ButtonStyle = DataDynamics.ActiveReports.Toolbar.ButtonStyle.TextAndIcon;
            //btn.Id = 6000;
            //btn.ImageIndex = 1;
            //btn.Caption = "Xoay";
            //btn.ToolTip = "Xoay";
            //arViewer.Toolbar.Tools.Insert(28, (DataDynamics.ActiveReports.Toolbar.Tool)btn);

			btn = new DataDynamics.ActiveReports.Toolbar.Button();
            btn.ButtonStyle = DataDynamics.ActiveReports.Toolbar.ButtonStyle.TextAndIcon;
			btn.Id=5003;
			btn.Caption = "Thoát";
			btn.ToolTip = "Ðóng báo cáo";
			arViewer.Toolbar.Tools.Insert(25, (DataDynamics.ActiveReports.Toolbar.Tool) btn);
		}
		private void arViewer_ToolClick(object sender, DataDynamics.ActiveReports.Toolbar.ToolClickEventArgs e)
		{
			try
			{
				switch(e.Tool.Id)
				{
					case 5001:
						this.SaveDocument();
						break;
					case 5002:
						this.ExportDocument();
						break;
					case 5003:
						this.Dispose();
						break;
                    //case 6000: 
                    //    this.RotateDocument();
                    //    break;
                    case 6666:
                        TNG_TaiSan.TienIch.ExportForm frm = new TNG_TaiSan.TienIch.ExportForm(arViewer.Document);
                        frm.ShowDialog();
                        break;
				}
			}
			catch(Exception exp)
			{
				MessageBox.Show(exp.ToString());
			}
		}
        private void RotateDocument() 
        {   
            
        }
		private void SaveDocument()
		{
			SaveFileDialog sfd = new SaveFileDialog();
			sfd.Title = "Save Report Document";
			sfd.Filter = "Report Document Files (*.rdf)|*.rdf";
			sfd.DefaultExt = "rdf";
			sfd.AddExtension = true;
			if (sfd.ShowDialog(this) == DialogResult.OK)
			{
				if (File.Exists(sfd.FileName))
				{
					if (MessageBox.Show(this, "Overwrite Existing File?", "Overwrite", MessageBoxButtons.YesNo) != DialogResult.Yes)
					{
						return;
					}
				}
				arViewer.Document.Save(sfd.FileName);
			}
		}

		private void ExportDocument()
		{
            TNG_TaiSan.TienIch.ExportForm frm = new TNG_TaiSan.TienIch.ExportForm(arViewer.Document);
            frm.ShowDialog();
		}

		private void miPrinterSetup_Click(object sender, System.EventArgs e)
		{
			if (this.arViewer.Document != null)
			{
				this.printDialog.Document = this.arViewer.Document.Printer;
				printDialog.ShowDialog(this);
			
			}

		}

		private void miExport_Click(object sender, System.EventArgs e)
		{
			this.ExportDocument();
		}

		private void miSaveDocument_Click(object sender, System.EventArgs e)
		{
			this.SaveDocument();
		}

		private void menuItem3_Click(object sender, System.EventArgs e)
		{
			this.Dispose();
		}

        private void miFile_Click(object sender, EventArgs e)
        {

        }

	}
}
