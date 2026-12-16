using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021A RID: 538
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wDataList : wElement, O__O__OoO_
	{
		// Token: 0x06001A1B RID: 6683 RVA: 0x000B9DC0 File Offset: 0x000B7FC0
		internal wDataList(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o_0.o_. = A_2;
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x000B9DD1 File Offset: 0x000B7FD1
		// (set) Token: 0x06001A1D RID: 6685 RVA: 0x000B9DD9 File Offset: 0x000B7FD9
		public string options
		{
			get
			{
				return this.o_0.o_.;
			}
			set
			{
				this.o_0.o_. = value;
			}
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000B9DE4 File Offset: 0x000B7FE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.AppendLine("<datalist id='" + base.ID + "' >");
			checked
			{
				if (Operators.CompareString(this.options, "", true) > 0)
				{
					string[] array = this.options.Split(new char[]
					{
						'|'
					});
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[]
						{
							':'
						});
						if (array2.Length > 1)
						{
							A_0.AppendLine(string.Concat(new string[]
							{
								" <option value='",
								array2[0],
								"' label='",
								array2[1],
								"'/>"
							}));
						}
						else
						{
							A_0.AppendLine(" <option value='" + array2[0] + "'>");
						}
					}
				}
				A_0.AppendLine("</datalist>");
			}
		}

		// Token: 0x04000AF8 RID: 2808
		private string <<EMPTY_NAME>>;
	}
}
