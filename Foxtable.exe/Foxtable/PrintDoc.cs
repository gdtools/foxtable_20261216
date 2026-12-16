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
	/// <summary>
	/// 专业报表
	/// </summary>
	// Token: 0x02000470 RID: 1136
	[o_00__("1167")]
	public class PrintDoc : C1PrintDocument
	{
		// Token: 0x06004D6C RID: 19820 RVA: 0x0022E4E0 File Offset: 0x0022C6E0
		public PrintDoc()
		{
			base.PageAdded += this.Document_PageAdded;
			this.Oo.0_ooOO00. = true;
			this.Oo._O0OooO_oo. = 12;
			base.DefaultUnit = UnitTypeEnum.Mm;
			base.ScriptingOptions.ExternalAssemblies.Add(Application.ExecutablePath);
			base.ScriptingOptions.Namespaces.Add("Foxtable");
		}

		/// <summary>
		/// 打印预览
		/// </summary>
		// Token: 0x06004D6D RID: 19821 RVA: 0x0022E547 File Offset: 0x0022C747
		[o_00__("3246")]
		public void Preview()
		{
			this.Preview(false);
		}

		/// <summary>
		/// 打印预览
		/// </summary>
		/// <param name="DisablePrintButton">是否禁止打印</param>
		// Token: 0x06004D6E RID: 19822 RVA: 0x0022E550 File Offset: 0x0022C750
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

		/// <summary>
		/// 打印
		/// </summary>
		// Token: 0x06004D6F RID: 19823 RVA: 0x0022E7F0 File Offset: 0x0022C9F0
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

		/// <summary>
		/// 将报表保存为HTML文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		/// <param name="ShowProcess">是否显示进度</param>
		// Token: 0x06004D70 RID: 19824 RVA: 0x0022E9B8 File Offset: 0x0022CBB8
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

		/// <summary>
		/// 将报表保存为HTML文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		// Token: 0x06004D71 RID: 19825 RVA: 0x0022EAD6 File Offset: 0x0022CCD6
		[o_00__("2450")]
		public void SaveHTM(string FileName)
		{
			this.SaveHTM(FileName, false);
		}

		/// <summary>
		/// 将报表保存为PDF文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		/// <param name="ShowProcess">是否显示进度</param>
		// Token: 0x06004D72 RID: 19826 RVA: 0x0022EAE0 File Offset: 0x0022CCE0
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

		/// <summary>
		/// 将报表保存为PDF文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		// Token: 0x06004D73 RID: 19827 RVA: 0x0022EBF7 File Offset: 0x0022CDF7
		[o_00__("2450")]
		public void SavePDF(string FileName)
		{
			this.SavePDF(FileName, true);
		}

		/// <summary>
		/// 将报表保存为图片文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		/// <param name="Resolution">可选参数，用于设置图片分辨率，默认为150，数值越大，图片越清晰，当然文件尺寸也会越大</param>
		/// <param name="ShowProcess">是否显示进度</param>
		// Token: 0x06004D74 RID: 19828 RVA: 0x0022EC04 File Offset: 0x0022CE04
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

		/// <summary>
		/// 将报表保存为图片文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		/// <param name="Resolution">可选参数，用于设置图片分辨率，默认为150，数值越大，图片越清晰，当然文件尺寸也会越大</param>
		// Token: 0x06004D75 RID: 19829 RVA: 0x0022ED2E File Offset: 0x0022CF2E
		[o_00__("2450")]
		public void SaveImage(string FileName, float Resolution = 150f)
		{
			this.SaveImage(FileName, Resolution, false);
		}

		/// <summary>
		/// 将报表保存为图片文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		/// <param name="ShowProcess">是否显示进度</param>
		// Token: 0x06004D76 RID: 19830 RVA: 0x0022ED39 File Offset: 0x0022CF39
		[o_00__("2450")]
		public void SaveImage(string FileName, bool showProcess)
		{
			this.SaveImage(FileName, 150f, showProcess);
		}

		// Token: 0x06004D77 RID: 19831 RVA: 0x0022ED48 File Offset: 0x0022CF48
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

		/// <summary>
		/// 指定打印机
		/// </summary>
		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06004D78 RID: 19832 RVA: 0x0022EDA0 File Offset: 0x0022CFA0
		// (set) Token: 0x06004D79 RID: 19833 RVA: 0x0022EDA8 File Offset: 0x0022CFA8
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

		/// <summary>
		/// 是否自动旋转
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06004D7A RID: 19834 RVA: 0x0022EE04 File Offset: 0x0022D004
		// (set) Token: 0x06004D7B RID: 19835 RVA: 0x0022EE0C File Offset: 0x0022D00C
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

		/// <summary>
		/// 页面设置
		/// </summary>
		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06004D7C RID: 19836 RVA: 0x0022EE15 File Offset: 0x0022D015
		[o_00__("1188")]
		public C1PageSettings PageSetting
		{
			get
			{
				return base.PageLayout.PageSettings;
			}
		}

		/// <summary>
		/// 页眉
		/// </summary>
		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06004D7D RID: 19837 RVA: 0x0022EE22 File Offset: 0x0022D022
		// (set) Token: 0x06004D7E RID: 19838 RVA: 0x0022EE2F File Offset: 0x0022D02F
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

		/// <summary>
		/// 页脚
		/// </summary>
		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06004D7F RID: 19839 RVA: 0x0022EE3D File Offset: 0x0022D03D
		// (set) Token: 0x06004D80 RID: 19840 RVA: 0x0022EE4A File Offset: 0x0022D04A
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

		/// <summary>
		/// 设置水印
		/// </summary>
		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06004D81 RID: 19841 RVA: 0x0022EE58 File Offset: 0x0022D058
		// (set) Token: 0x06004D82 RID: 19842 RVA: 0x0022EE65 File Offset: 0x0022D065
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

		/// <summary>
		/// 设置纸张来源纸盒
		/// </summary>
		/// <returns></returns>
		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06004D83 RID: 19843 RVA: 0x0022EE73 File Offset: 0x0022D073
		// (set) Token: 0x06004D84 RID: 19844 RVA: 0x0022EE7C File Offset: 0x0022D07C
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

		/// <summary>
		/// 分栏打印
		/// </summary>
		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06004D85 RID: 19845 RVA: 0x0022EF30 File Offset: 0x0022D130
		[o_00__("1193")]
		public PageColumnDefCollection Columns
		{
			get
			{
				return base.PageLayout.Columns;
			}
		}

		// Token: 0x04001FA2 RID: 8098
		private O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001FA3 RID: 8099
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FA4 RID: 8100
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FA5 RID: 8101
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FA6 RID: 8102
		private int <<EMPTY_NAME>>;
	}
}
