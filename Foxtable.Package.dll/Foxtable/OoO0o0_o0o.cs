using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200009D RID: 157
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OoO0o0_o0o : IComparer
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x0001E258 File Offset: 0x0001C458
		public OoO0o0_o0o(string A_0, bool A_1)
		{
			this.o00O.O0oooO0o_. = '\0';
			this.o00O.O0oooO0o_. = A_0;
			this.o00O.O0oooO0o_. = A_1;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001E275 File Offset: 0x0001C475
		public OoO0o0_o0o(string A_0, bool A_1, char A_2)
		{
			this.o00O.O0oooO0o_. = '\0';
			this.o00O.O0oooO0o_. = A_0;
			this.o00O.O0oooO0o_. = A_1;
			this.o00O.O0oooO0o_. = A_2;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001E29C File Offset: 0x0001C49C
		private int <<EMPTY_NAME>>(DataRowView A_0, DataRowView A_1)
		{
			int num = 0;
			if (A_0.Row.IsNull(this.o00O.O0oooO0o_.) || A_1.Row.IsNull(this.o00O.O0oooO0o_.))
			{
				if (!A_0.Row.IsNull(this.o00O.O0oooO0o_.))
				{
					num = 1;
				}
				else if (!A_1.Row.IsNull(this.o00O.O0oooO0o_.))
				{
					num = -1;
				}
			}
			else if (this.o00O.O0oooO0o_. > '\0' && A_0.DataView.Table.Columns[this.o00O.O0oooO0o_.].DataType == typeof(string))
			{
				string[] array = A_0[this.o00O.O0oooO0o_.].ToString().Split(new char[]
				{
					this.o00O.O0oooO0o_.
				});
				string[] array2 = A_1[this.o00O.O0oooO0o_.].ToString().Split(new char[]
				{
					this.o00O.O0oooO0o_.
				});
				if (array.All(new Func<string, bool>(this.o00O.O0oooO0o_.)) && array2.All(new Func<string, bool>(this.o00O.O0oooO0o_.)))
				{
					int num2 = Math.Min(array.Length, array2.Length) - 1;
					for (int i = 0; i <= num2; i++)
					{
						num = Comparer<int>.Default.Compare(Conversions.ToInteger(array[i]), Conversions.ToInteger(array2[i]));
						if (num != 0)
						{
							break;
						}
					}
					if (num == 0)
					{
						num = Comparer<int>.Default.Compare(array.Length, array2.Length);
					}
				}
				else
				{
					num = Comparer.DefaultInvariant.Compare(RuntimeHelpers.GetObjectValue(A_0[this.o00O.O0oooO0o_.]), RuntimeHelpers.GetObjectValue(A_1[this.o00O.O0oooO0o_.]));
				}
			}
			else
			{
				num = Comparer.DefaultInvariant.Compare(RuntimeHelpers.GetObjectValue(A_0[this.o00O.O0oooO0o_.]), RuntimeHelpers.GetObjectValue(A_1[this.o00O.O0oooO0o_.]));
			}
			int result;
			if (!this.o00O.O0oooO0o_.)
			{
				result = num;
			}
			else
			{
				result = -num;
			}
			return result;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001E47C File Offset: 0x0001C67C
		private bool <<EMPTY_NAME>>(string A_0)
		{
			int num;
			return int.TryParse(A_0, out num);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001E494 File Offset: 0x0001C694
		public int <<EMPTY_NAME>>(object A_0, object A_1)
		{
			int result;
			if (A_0 == null || A_1 == null)
			{
				if (A_0 != null)
				{
					result = 1;
				}
				else if (A_1 != null)
				{
					result = -1;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = this.o00O.O0oooO0o_.((DataRowView)A_0, (DataRowView)A_1);
			}
			return result;
		}

		// Token: 0x04000165 RID: 357
		private string <<EMPTY_NAME>>;

		// Token: 0x04000166 RID: 358
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000167 RID: 359
		private char <<EMPTY_NAME>>;
	}
}
