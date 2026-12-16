using System;
using C1.Win.C1Document;
using C1.Win.C1Document.Export;

namespace Foxtable
{
	// Token: 0x02000459 RID: 1113
	public class PDFSource : C1PdfDocumentSource
	{
		// Token: 0x06004A8C RID: 19084 RVA: 0x001F66F4 File Offset: 0x001F48F4
		public void Save(string FileName)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			this.PdfFilter.FileName = FileName;
			if (this.O0.o0o. != null)
			{
				this.PdfFilter.DocumentInfo = this.O0.o0o.;
			}
			base.Export(this.PdfFilter);
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x001F6758 File Offset: 0x001F4958
		public void SaveToHTML(string FileName)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			this.HtmlFilter.FileName = FileName;
			if (this.O0.o0o. != null)
			{
				this.HtmlFilter.DocumentInfo = this.O0.o0o.;
			}
			base.Export(this.HtmlFilter);
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06004A8E RID: 19086 RVA: 0x001F67BA File Offset: 0x001F49BA
		public PdfSecurityOptions Security
		{
			get
			{
				return this.PdfFilter.PdfSecurityOptions;
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x001F67C7 File Offset: 0x001F49C7
		public DocumentInfo DocumentInfo
		{
			get
			{
				if (this.O0.o0o. == null)
				{
					this.O0.o0o. = new DocumentInfo();
				}
				return this.O0.o0o.;
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06004A90 RID: 19088 RVA: 0x001F67E2 File Offset: 0x001F49E2
		public PdfFilter PdfFilter
		{
			get
			{
				if (this.O0.o0o. == null)
				{
					this.O0.o0o. = new PdfFilter();
				}
				return this.O0.o0o.;
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06004A91 RID: 19089 RVA: 0x001F67FD File Offset: 0x001F49FD
		public HtmlFilter HtmlFilter
		{
			get
			{
				if (this.O0.o0o. == null)
				{
					this.O0.o0o. = new HtmlFilter();
				}
				return this.O0.o0o.;
			}
		}

		// Token: 0x04001E94 RID: 7828
		private DocumentInfo <<EMPTY_NAME>>;

		// Token: 0x04001E95 RID: 7829
		private PdfFilter <<EMPTY_NAME>>;

		// Token: 0x04001E96 RID: 7830
		private HtmlFilter <<EMPTY_NAME>>;
	}
}
