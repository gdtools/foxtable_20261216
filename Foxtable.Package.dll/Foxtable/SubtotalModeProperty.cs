using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200032B RID: 811
	internal class SubtotalModeProperty
	{
		// Token: 0x06002F8E RID: 12174 RVA: 0x00135894 File Offset: 0x00133A94
		public SubtotalModeProperty(SubtotalGroupCollection A_0, bool A_1, bool A_2, bool A_3)
		{
			this.o0.O0Oo0. = A_0;
			this.ooo_._. = A_2;
			this.OoOo.0_o0o. = A_1;
			this.O00o.O. = A_3;
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x001358BC File Offset: 0x00133ABC
		// (set) Token: 0x06002F90 RID: 12176 RVA: 0x00135938 File Offset: 0x00133B38
		public string SubtotalGroups
		{
			get
			{
				string text = "";
				try
				{
					foreach (SubtotalGroup a_ in this.o0.O0Oo0.)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<SubtotalGroup> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.OoOo.0_o0o. = value;
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x00135941 File Offset: 0x00133B41
		// (set) Token: 0x06002F92 RID: 12178 RVA: 0x00135949 File Offset: 0x00133B49
		public bool GroupAboveData
		{
			get
			{
				return this.OoOo.0_o0o.;
			}
			set
			{
				this.OoOo.0_o0o. = value;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x00135952 File Offset: 0x00133B52
		// (set) Token: 0x06002F94 RID: 12180 RVA: 0x0013595A File Offset: 0x00133B5A
		public bool TreeVisible
		{
			get
			{
				return this.ooo_._.;
			}
			set
			{
				this.ooo_._. = value;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x00135963 File Offset: 0x00133B63
		// (set) Token: 0x06002F96 RID: 12182 RVA: 0x0013596B File Offset: 0x00133B6B
		public bool SpillNode
		{
			get
			{
				return this.O00o.O.;
			}
			set
			{
				this.O00o.O. = value;
			}
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x00135974 File Offset: 0x00133B74
		internal void Restore()
		{
			string[] array = this.OoOo.0_o0o..Split(new char[]
			{
				'\r'
			}, StringSplitOptions.RemoveEmptyEntries);
			this.o0.O0Oo0..Clear();
			foreach (string a_ in array)
			{
				SubtotalGroup subtotalGroup = new SubtotalGroup();
				O__OO0__O.oO_OO0.OOoOO.(subtotalGroup, a_, '\n');
				this.o0.O0Oo0..Add(subtotalGroup);
			}
		}

		// Token: 0x0400133F RID: 4927
		private SubtotalGroupCollection <<EMPTY_NAME>>;

		// Token: 0x04001340 RID: 4928
		private string <<EMPTY_NAME>>;

		// Token: 0x04001341 RID: 4929
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001342 RID: 4930
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001343 RID: 4931
		private bool <<EMPTY_NAME>>;
	}
}
