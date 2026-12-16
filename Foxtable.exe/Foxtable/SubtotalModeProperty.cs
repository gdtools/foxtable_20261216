using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200033A RID: 826
	internal class SubtotalModeProperty
	{
		// Token: 0x060031AD RID: 12717 RVA: 0x00154E8C File Offset: 0x0015308C
		public SubtotalModeProperty(SubtotalGroupCollection A_0, bool A_1, bool A_2, bool A_3)
		{
			this.o0.O0Oo0. = A_0;
			this.ooo_._. = A_2;
			this.OoOo.0_o0o. = A_1;
			this.O00o.O. = A_3;
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x060031AE RID: 12718 RVA: 0x00154EB4 File Offset: 0x001530B4
		// (set) Token: 0x060031AF RID: 12719 RVA: 0x00154F30 File Offset: 0x00153130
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

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x060031B0 RID: 12720 RVA: 0x00154F39 File Offset: 0x00153139
		// (set) Token: 0x060031B1 RID: 12721 RVA: 0x00154F41 File Offset: 0x00153141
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

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x060031B2 RID: 12722 RVA: 0x00154F4A File Offset: 0x0015314A
		// (set) Token: 0x060031B3 RID: 12723 RVA: 0x00154F52 File Offset: 0x00153152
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

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x060031B4 RID: 12724 RVA: 0x00154F5B File Offset: 0x0015315B
		// (set) Token: 0x060031B5 RID: 12725 RVA: 0x00154F63 File Offset: 0x00153163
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

		// Token: 0x060031B6 RID: 12726 RVA: 0x00154F6C File Offset: 0x0015316C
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

		// Token: 0x0400140F RID: 5135
		private SubtotalGroupCollection <<EMPTY_NAME>>;

		// Token: 0x04001410 RID: 5136
		private string <<EMPTY_NAME>>;

		// Token: 0x04001411 RID: 5137
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001412 RID: 5138
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001413 RID: 5139
		private bool <<EMPTY_NAME>>;
	}
}
