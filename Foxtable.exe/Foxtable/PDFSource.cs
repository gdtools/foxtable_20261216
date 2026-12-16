using System;
using C1.Win.C1Document;
using C1.Win.C1Document.Export;

namespace Foxtable
{
	// Token: 0x0200046B RID: 1131
	public class PDFSource : C1PdfDocumentSource
	{
		// Token: 0x06004D45 RID: 19781 RVA: 0x0022D6BC File Offset: 0x0022B8BC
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

		// Token: 0x06004D46 RID: 19782 RVA: 0x0022D720 File Offset: 0x0022B920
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

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06004D47 RID: 19783 RVA: 0x0022D782 File Offset: 0x0022B982
		public PdfSecurityOptions Security
		{
			get
			{
				return this.PdfFilter.PdfSecurityOptions;
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06004D48 RID: 19784 RVA: 0x0022D78F File Offset: 0x0022B98F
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

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06004D49 RID: 19785 RVA: 0x0022D7AA File Offset: 0x0022B9AA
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

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06004D4A RID: 19786 RVA: 0x0022D7C5 File Offset: 0x0022B9C5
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

		// Token: 0x04001F84 RID: 8068
		private DocumentInfo <<EMPTY_NAME>>;

		// Token: 0x04001F85 RID: 8069
		private PdfFilter <<EMPTY_NAME>>;

		// Token: 0x04001F86 RID: 8070
		private HtmlFilter <<EMPTY_NAME>>;
	}
}
