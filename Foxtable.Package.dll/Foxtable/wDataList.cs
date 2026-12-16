using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200020D RID: 525
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wDataList : wElement, O__O__OoO_
	{
		// Token: 0x060018CC RID: 6348 RVA: 0x000A1998 File Offset: 0x0009FB98
		internal wDataList(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o_0.o_. = A_2;
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x000A19A9 File Offset: 0x0009FBA9
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x000A19B1 File Offset: 0x0009FBB1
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

		// Token: 0x060018CF RID: 6351 RVA: 0x000A19BC File Offset: 0x0009FBBC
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

		// Token: 0x04000A6B RID: 2667
		private string <<EMPTY_NAME>>;
	}
}
