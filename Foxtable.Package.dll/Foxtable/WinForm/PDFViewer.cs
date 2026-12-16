using System;
using System.IO;
using System.Runtime.InteropServices;
using C1.Win.C1Document;
using C1.Win.FlexViewer;

namespace Foxtable.WinForm
{
	// Token: 0x020004F9 RID: 1273
	[ComVisible(true)]
	public class PDFViewer : Control
	{
		// Token: 0x06005180 RID: 20864 RVA: 0x0021B258 File Offset: 0x00219458
		internal PDFViewer(C1FlexViewer A_0) : base(A_0, ControlTypeEnum.PDFViewer)
		{
			this.O00Oo._0Oo0. = A_0;
			this.O00Oo._0Oo0..Ribbon.ConfigToolBar.Visible = false;
			this.O00Oo._0Oo0..Ribbon.TopToolBar.Visible = false;
			this.O00Oo._0Oo0..Ribbon.BottomToolBar.Visible = false;
			this.O00Oo._0Oo0..Ribbon.Qat.Visible = false;
			this.O00Oo._0Oo0..ShowOutlines = true;
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06005181 RID: 20865 RVA: 0x0021B2D9 File Offset: 0x002194D9
		// (set) Token: 0x06005182 RID: 20866 RVA: 0x0021B2EB File Offset: 0x002194EB
		public bool RibbonVisible
		{
			get
			{
				return this.O00Oo._0Oo0..Ribbon.Visible;
			}
			set
			{
				this.O00Oo._0Oo0..Ribbon.Visible = value;
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06005183 RID: 20867 RVA: 0x0021B2FE File Offset: 0x002194FE
		// (set) Token: 0x06005184 RID: 20868 RVA: 0x0021B310 File Offset: 0x00219510
		public bool StatusBarVisible
		{
			get
			{
				return this.O00Oo._0Oo0..StatusBar.Visible;
			}
			set
			{
				this.O00Oo._0Oo0..StatusBar.Visible = value;
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06005185 RID: 20869 RVA: 0x0021B323 File Offset: 0x00219523
		public C1FlexViewer BaseViewer
		{
			get
			{
				return this.O00Oo._0Oo0.;
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06005186 RID: 20870 RVA: 0x0021B32B File Offset: 0x0021952B
		public RibbonElements RibbonElements
		{
			get
			{
				return this.O00Oo._0Oo0..RibbonElements;
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06005187 RID: 20871 RVA: 0x0021B338 File Offset: 0x00219538
		public StatusBarElements StatusBarElements
		{
			get
			{
				return this.O00Oo._0Oo0..StatusBarElements;
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06005188 RID: 20872 RVA: 0x0021B345 File Offset: 0x00219545
		public SearchBarElements SearchBarElements
		{
			get
			{
				return this.O00Oo._0Oo0..SearchBarElements;
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06005189 RID: 20873 RVA: 0x0021B352 File Offset: 0x00219552
		public ContextMenuElements ContextMenuElements
		{
			get
			{
				return this.O00Oo._0Oo0..ContextMenuElements;
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x0600518A RID: 20874 RVA: 0x0021B35F File Offset: 0x0021955F
		public ToolBarElements ToolBarElements
		{
			get
			{
				return this.O00Oo._0Oo0..ToolBarElements;
			}
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x0021B36C File Offset: 0x0021956C
		public void ExecuteAction(FlexViewerAction action)
		{
			this.O00Oo._0Oo0..ExecuteAction(action);
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x0600518C RID: 20876 RVA: 0x0021B37A File Offset: 0x0021957A
		// (set) Token: 0x0600518D RID: 20877 RVA: 0x0021B384 File Offset: 0x00219584
		public PDFCreator SourceDocument
		{
			get
			{
				return this.O0__o00_0_.0_.;
			}
			set
			{
				this.O0__o00_0_.0_. = value;
				C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
				MemoryStream memoryStream = new MemoryStream();
				value.Save(memoryStream);
				c1PdfDocumentSource.LoadFromStream(memoryStream);
				memoryStream.Close();
				memoryStream.Dispose();
				this.O00Oo._0Oo0..DocumentSource = c1PdfDocumentSource;
			}
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x0021B3CC File Offset: 0x002195CC
		public void LoadFromFile(string file)
		{
			C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
			c1PdfDocumentSource.LoadFromFile(file);
			this.O00Oo._0Oo0..DocumentSource = c1PdfDocumentSource;
		}

		// Token: 0x040021C6 RID: 8646
		private C1FlexViewer <<EMPTY_NAME>>;

		// Token: 0x040021C7 RID: 8647
		private PDFCreator <<EMPTY_NAME>>;
	}
}
