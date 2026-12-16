using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Windows.Forms;
using C1.C1Preview;
using C1.C1Preview.Export;
using C1.Win.C1Preview;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200045E RID: 1118
	[o_00__("1167")]
	public class PrintDoc : C1PrintDocument
	{
		// Token: 0x06004AB3 RID: 19123 RVA: 0x001F7518 File Offset: 0x001F5718
		public PrintDoc()
		{
			base.PageAdded += this.Document_PageAdded;
			this.Oo.0_ooOO00. = true;
			this.Oo._O0OooO_oo. = 12;
			base.DefaultUnit = UnitTypeEnum.Mm;
			base.ScriptingOptions.ExternalAssemblies.Add(Application.ExecutablePath);
			base.ScriptingOptions.Namespaces.Add("Foxtable");
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x001F757F File Offset: 0x001F577F
		[o_00__("3246")]
		public void Preview()
		{
			this.Preview(false);
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x001F7588 File Offset: 0x001F5788
		[o_00__("3246")]
		public void Preview(bool DisablePrintButton)
		{
			this.Oo._O0OooO_oo. = new O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002();
			this.Oo._O0OooO_oo..OOoOoO_O._.("准备生成页面...");
			this.Oo._O0OooO_oo..Show(Main.O0.oOO00.);
			Application.DoEvents();
			try
			{
				if (O00O0_oo_.O.0_oO_0O0_.())
				{
					O0_0_O__.oO_0.o0o0o.(this);
				}
				base.Generate();
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				this.Oo._O0OooO_oo..Close();
			}
			if (base.Cancel)
			{
				this.Oo._O0OooO_oo..Close();
				return;
			}
			this.Oo._O0OooO_oo..OOoOoO_O._.("准备预览...");
			this.Oo._O0OooO_oo..OOoOoO_O._.().Enabled = false;
			Application.DoEvents();
			C1PrintPreviewDialog c1PrintPreviewDialog = new C1PrintPreviewDialog();
			c1PrintPreviewDialog.ShowInTaskbar = false;
			c1PrintPreviewDialog.PreviewPane.ZoomMode = ZoomModeEnum.ActualSize;
			c1PrintPreviewDialog.PreviewPane.PrintOptions.AutoRotate = this.AutoRotate;
			c1PrintPreviewDialog.PreviewPane.PrintOptions.CenterPage = false;
			c1PrintPreviewDialog.PreviewPane.PrintOptions.PageScaling = PageScalingEnum.None;
			c1PrintPreviewDialog.Text = "打印预览";
			c1PrintPreviewDialog.Icon = a.OoO.0_Oo.();
			c1PrintPreviewDialog.Document = this;
			c1PrintPreviewDialog.PreviewPane.PrinterSettings = base.PageLayout.PageSettings.ToPageSettings().PrinterSettings;
			c1PrintPreviewDialog.PreviewPane.PrinterSettings.PrinterName = this.PrinterName;
			c1PrintPreviewDialog.PreviewPane.PrintOptions.AutoRotate = this.AutoRotate;
			if (Operators.CompareString(this.PaperSource, "", true) > 0)
			{
				try
				{
					foreach (object obj in c1PrintPreviewDialog.PreviewPane.PrinterSettings.PaperSources)
					{
						PaperSource paperSource = (PaperSource)obj;
						if (Operators.CompareString(paperSource.SourceName, this.PaperSource, true) == 0)
						{
							base.PageLayout.PageSettings.PaperSourceKind = paperSource.Kind;
							c1PrintPreviewDialog.PreviewPane.PageSettings.PaperSource = paperSource;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			c1PrintPreviewDialog.WindowState = FormWindowState.Maximized;
			Application.DoEvents();
			c1PrintPreviewDialog.PreviewPane.PrintOptions.AutoRotate = this.AutoRotate;
			this.Oo._O0OooO_oo..Close();
			if (DisablePrintButton)
			{
				c1PrintPreviewDialog.Show();
				c1PrintPreviewDialog.Hide();
				O00O0_oo_.Ooo_Oo.O0ooO.(c1PrintPreviewDialog);
				c1PrintPreviewDialog.ShowDialog();
			}
			else
			{
				c1PrintPreviewDialog.ShowDialog();
			}
			this.Oo._O0OooO_oo..Dispose();
			this.Oo._O0OooO_oo. = null;
			c1PrintPreviewDialog.Dispose();
			base.Body.Children.Clear();
			base.Dispose();
			GC.Collect();
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x001F7828 File Offset: 0x001F5A28
		public new void Print()
		{
			this.Oo._O0OooO_oo. = new O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002();
			this.Oo._O0OooO_oo..OOoOoO_O._.("准备生成页面...");
			this.Oo._O0OooO_oo..Show(Main.O0.oOO00.);
			Application.DoEvents();
			if (O00O0_oo_.O.0_oO_0O0_.())
			{
				O0_0_O__.oO_0.o0o0o.(this);
			}
			base.Generate();
			if (base.Cancel)
			{
				this.Oo._O0OooO_oo..Close();
				return;
			}
			this.Oo._O0OooO_oo..OOoOoO_O._.("开始打印...");
			this.Oo._O0OooO_oo..OOoOoO_O._.().Enabled = false;
			Application.DoEvents();
			PrinterSettings printerSettings = base.PageLayout.PageSettings.ToPageSettings().PrinterSettings;
			C1PrintManager c1PrintManager = new C1PrintManager();
			c1PrintManager.PrintOptions.AutoRotate = this.AutoRotate;
			c1PrintManager.PrintOptions.CenterPage = false;
			c1PrintManager.PrintOptions.PageScaling = PageScalingEnum.None;
			if (Operators.CompareString(this.PrinterName, "", true) > 0)
			{
				printerSettings.PrinterName = this.PrinterName;
			}
			if (Operators.CompareString(this.PaperSource, "", true) > 0)
			{
				try
				{
					foreach (object obj in printerSettings.PaperSources)
					{
						PaperSource paperSource = (PaperSource)obj;
						if (Operators.CompareString(paperSource.SourceName, this.PaperSource, true) == 0)
						{
							base.PageLayout.PageSettings.PaperSourceKind = paperSource.Kind;
						}
					}
					goto IL_165;
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			c1PrintManager.PrintOptions.AutoPaperSource = true;
			IL_165:
			c1PrintManager.Document = this;
			c1PrintManager.Print(printerSettings);
			this.Oo._O0OooO_oo..Close();
			this.Oo._O0OooO_oo..Dispose();
			this.Oo._O0OooO_oo. = null;
			base.Body.Children.Clear();
			base.Dispose();
			GC.Collect();
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x001F79F0 File Offset: 0x001F5BF0
		[o_00__("2450")]
		public void SaveHTM(string FileName, bool ShowProcess)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			if (ShowProcess)
			{
				this.Oo._O0OooO_oo. = new O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002();
				this.Oo._O0OooO_oo..Text = "生成进度";
				this.Oo._O0OooO_oo..OOoOoO_O._.("准备生成页面...");
				this.Oo._O0OooO_oo..Show(Main.O0.oOO00.);
			}
			Application.DoEvents();
			if (O00O0_oo_.O.0_oO_0O0_.())
			{
				O0_0_O__.oO_0.o0o0o.(this);
			}
			base.Generate();
			if (!base.Cancel)
			{
				if (ShowProcess)
				{
					this.Oo._O0OooO_oo..OOoOoO_O._.("正在保存...");
					this.Oo._O0OooO_oo..OOoOoO_O._.().Enabled = false;
				}
				Application.DoEvents();
				new HtmlExporter
				{
					Document = this,
					FixedPositioning = true,
					ShowOptions = false,
					Preview = false
				}.Export(FileName);
				if (ShowProcess)
				{
					this.Oo._O0OooO_oo..Close();
					this.Oo._O0OooO_oo..Dispose();
					this.Oo._O0OooO_oo. = null;
				}
				base.Body.Children.Clear();
				base.Dispose();
				GC.Collect();
			}
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x001F7B0E File Offset: 0x001F5D0E
		[o_00__("2450")]
		public void SaveHTM(string FileName)
		{
			this.SaveHTM(FileName, false);
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x001F7B18 File Offset: 0x001F5D18
		[o_00__("2450")]
		public void SavePDF(string FileName, bool ShowProcess)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			if (ShowProcess)
			{
				this.Oo._O0OooO_oo. = new O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002();
				this.Oo._O0OooO_oo..Text = "生成进度";
				this.Oo._O0OooO_oo..OOoOoO_O._.("准备生成页面...");
				this.Oo._O0OooO_oo..Show(Main.O0.oOO00.);
			}
			Application.DoEvents();
			if (O00O0_oo_.O.0_oO_0O0_.())
			{
				O0_0_O__.oO_0.o0o0o.(this);
			}
			base.Generate();
			if (!base.Cancel)
			{
				if (ShowProcess)
				{
					this.Oo._O0OooO_oo..OOoOoO_O._.("正在保存...");
					this.Oo._O0OooO_oo..OOoOoO_O._.().Enabled = false;
				}
				Application.DoEvents();
				new PdfExporter
				{
					Document = this,
					ShowOptions = false,
					Preview = false
				}.Export(FileName);
				if (ShowProcess)
				{
					this.Oo._O0OooO_oo..Close();
					this.Oo._O0OooO_oo..Dispose();
					this.Oo._O0OooO_oo. = null;
				}
				base.Body.Children.Clear();
				base.Dispose();
				GC.Collect();
			}
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x001F7C2F File Offset: 0x001F5E2F
		[o_00__("2450")]
		public void SavePDF(string FileName)
		{
			this.SavePDF(FileName, true);
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x001F7C3C File Offset: 0x001F5E3C
		[o_00__("2450")]
		public void SaveImage(string FileName, float Resolution, bool ShowProcess)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			if (ShowProcess)
			{
				this.Oo._O0OooO_oo. = new O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002();
				this.Oo._O0OooO_oo..Text = "生成进度";
				this.Oo._O0OooO_oo..OOoOoO_O._.("准备生成页面...");
				this.Oo._O0OooO_oo..Show(Main.O0.oOO00.);
			}
			Application.DoEvents();
			if (O00O0_oo_.O.0_oO_0O0_.())
			{
				O0_0_O__.oO_0.o0o0o.(this);
			}
			base.Generate();
			if (!base.Cancel)
			{
				if (ShowProcess)
				{
					this.Oo._O0OooO_oo..OOoOoO_O._.("正在保存...");
					this.Oo._O0OooO_oo..OOoOoO_O._.().Enabled = false;
				}
				Application.DoEvents();
				new ImageExporter
				{
					ImageFormat = O00O0_oo_.O_._0o_Oo0.(FileName),
					Resolution = Resolution,
					Document = this,
					ShowOptions = false,
					Preview = false
				}.Export(FileName);
				if (ShowProcess)
				{
					this.Oo._O0OooO_oo..Close();
					this.Oo._O0OooO_oo..Dispose();
					this.Oo._O0OooO_oo. = null;
				}
				base.Body.Children.Clear();
				base.Dispose();
				GC.Collect();
			}
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x001F7D66 File Offset: 0x001F5F66
		[o_00__("2450")]
		public void SaveImage(string FileName, float Resolution = 150f)
		{
			this.SaveImage(FileName, Resolution, false);
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x001F7D71 File Offset: 0x001F5F71
		[o_00__("2450")]
		public void SaveImage(string FileName, bool showProcess)
		{
			this.SaveImage(FileName, 150f, showProcess);
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x001F7D80 File Offset: 0x001F5F80
		private void Document_PageAdded(C1PrintDocument sender, PageEventArgs e)
		{
			if (this.Oo._O0OooO_oo. != null)
			{
				this.Oo._O0OooO_oo..OOoOoO_O._.("正在生成第" + Conversions.ToString(base.Pages.Count) + "页...");
				Application.DoEvents();
				if (this.Oo._O0OooO_oo..OOoOoO_O._.())
				{
					base.Cancel = true;
				}
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06004ABF RID: 19135 RVA: 0x001F7DD8 File Offset: 0x001F5FD8
		// (set) Token: 0x06004AC0 RID: 19136 RVA: 0x001F7DE0 File Offset: 0x001F5FE0
		[o_00__("1588")]
		public string PrinterName
		{
			get
			{
				return this.Oo.0_ooOO00.;
			}
			set
			{
				try
				{
					List<string>.Enumerator enumerator = OO_00oOO.InstalledPrinters.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current, value, true) == 0)
						{
							this.Oo.0_ooOO00. = value;
						}
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06004AC1 RID: 19137 RVA: 0x001F7E3C File Offset: 0x001F603C
		// (set) Token: 0x06004AC2 RID: 19138 RVA: 0x001F7E44 File Offset: 0x001F6044
		[o_00__("1589")]
		public bool AutoRotate
		{
			get
			{
				return this.Oo.0_ooOO00.;
			}
			set
			{
				this.Oo.0_ooOO00. = value;
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06004AC3 RID: 19139 RVA: 0x001F7E4D File Offset: 0x001F604D
		[o_00__("1188")]
		public C1PageSettings PageSetting
		{
			get
			{
				return base.PageLayout.PageSettings;
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06004AC4 RID: 19140 RVA: 0x001F7E5A File Offset: 0x001F605A
		// (set) Token: 0x06004AC5 RID: 19141 RVA: 0x001F7E67 File Offset: 0x001F6067
		[o_00__("1197")]
		public RenderObject PageHeader
		{
			get
			{
				return base.PageLayout.PageHeader;
			}
			set
			{
				base.PageLayout.PageHeader = value;
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06004AC6 RID: 19142 RVA: 0x001F7E75 File Offset: 0x001F6075
		// (set) Token: 0x06004AC7 RID: 19143 RVA: 0x001F7E82 File Offset: 0x001F6082
		[o_00__("1197")]
		public RenderObject PageFooter
		{
			get
			{
				return base.PageLayout.PageFooter;
			}
			set
			{
				base.PageLayout.PageFooter = value;
			}
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06004AC8 RID: 19144 RVA: 0x001F7E90 File Offset: 0x001F6090
		// (set) Token: 0x06004AC9 RID: 19145 RVA: 0x001F7E9D File Offset: 0x001F609D
		[o_00__("1198")]
		public RenderObject WaterMark
		{
			get
			{
				return base.PageLayout.Watermark;
			}
			set
			{
				base.PageLayout.Watermark = value;
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06004ACA RID: 19146 RVA: 0x001F7EAB File Offset: 0x001F60AB
		// (set) Token: 0x06004ACB RID: 19147 RVA: 0x001F7EB4 File Offset: 0x001F60B4
		public string PaperSource
		{
			get
			{
				return this.Ooo0oO.___0_OO.;
			}
			set
			{
				PrinterSettings printerSettings = new PrinterSettings();
				if (Operators.CompareString(this.PrinterName, "", true) > 0)
				{
					printerSettings.PrinterName = this.PrinterName;
				}
				else
				{
					printerSettings.PrinterName = base.PageLayout.PageSettings.ToPageSettings().PrinterSettings.PrinterName;
				}
				try
				{
					IEnumerator enumerator = printerSettings.PaperSources.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(((PaperSource)enumerator.Current).SourceName, value, true) == 0)
						{
							this.Ooo0oO.___0_OO. = value;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06004ACC RID: 19148 RVA: 0x001F7F68 File Offset: 0x001F6168
		[o_00__("1193")]
		public PageColumnDefCollection Columns
		{
			get
			{
				return base.PageLayout.Columns;
			}
		}

		// Token: 0x04001EB2 RID: 7858
		private O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001EB3 RID: 7859
		private string <<EMPTY_NAME>>;

		// Token: 0x04001EB4 RID: 7860
		private string <<EMPTY_NAME>>;

		// Token: 0x04001EB5 RID: 7861
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001EB6 RID: 7862
		private int <<EMPTY_NAME>>;
	}
}
