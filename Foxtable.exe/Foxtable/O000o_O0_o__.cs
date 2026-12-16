using System;
using ActiproSoftware.Text;
using ActiproSoftware.Text.Languages.DotNet;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor.Outlining;

namespace Foxtable
{
	// Token: 0x0200006C RID: 108
	internal class O000o_O0_o__ : IOutliner
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x000170F8 File Offset: 0x000152F8
		public AutomaticOutliningUpdateTrigger <<EMPTY_NAME>>()
		{
			return AutomaticOutliningUpdateTrigger.ParseDataChanged;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000170FC File Offset: 0x000152FC
		public IOutliningSource <<EMPTY_NAME>>(ITextSnapshot A_0)
		{
			if (A_0 != null)
			{
				ICodeDocument codeDocument = A_0.Document as ICodeDocument;
				if (codeDocument != null)
				{
					IDotNetParseData dotNetParseData = codeDocument.ParseData as IDotNetParseData;
					if (dotNetParseData != null)
					{
						oO0OoO0 oO0OoO = new oO0OoO0(dotNetParseData.Snapshot);
						oO0OoO.TranslateTo(A_0);
						return oO0OoO;
					}
				}
			}
			return null;
		}
	}
}
