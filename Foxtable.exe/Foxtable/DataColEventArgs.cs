using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FF RID: 767
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataColEventArgs
	{
		// Token: 0x060029B2 RID: 10674 RVA: 0x0012B2F0 File Offset: 0x001294F0
		public DataColEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, object A_3, object A_4)
		{
			if (A_3 == DBNull.Value)
			{
				A_3 = null;
			}
			if (A_4 == DBNull.Value)
			{
				A_4 = null;
			}
			this.ooo0ooOOOo_.O. = A_0;
			this.ooo0ooOOOo_.O. = A_1;
			this.ooo0ooOOOo_.O. = A_2;
			this.ooo0ooOOOo_.O. = RuntimeHelpers.GetObjectValue(A_3);
			this.O0.0. = RuntimeHelpers.GetObjectValue(A_4);
		}

		/// <summary>
		/// 触发事件的DataTable
		/// </summary>
		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x0012B34A File Offset: 0x0012954A
		public DataTable DataTable
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
		}

		/// <summary>
		/// 触发事件的DataRow
		/// </summary>
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x0012B352 File Offset: 0x00129552
		public DataRow DataRow
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
		}

		/// <summary>
		/// 触发事件的DataCol
		/// </summary>
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x0012B35A File Offset: 0x0012955A
		public DataCol DataCol
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
		}

		/// <summary>
		/// 新值
		/// </summary>
		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060029B6 RID: 10678 RVA: 0x0012B362 File Offset: 0x00129562
		// (set) Token: 0x060029B7 RID: 10679 RVA: 0x0012B36A File Offset: 0x0012956A
		public object NewValue
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
			set
			{
				this.ooo0ooOOOo_.O. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 原值
		/// </summary>
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060029B8 RID: 10680 RVA: 0x0012B378 File Offset: 0x00129578
		public object OldValue
		{
			get
			{
				return this.O0.0.;
			}
		}

		/// <summary>
		/// 设置为True，可取消修改
		/// </summary>
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060029B9 RID: 10681 RVA: 0x0012B380 File Offset: 0x00129580
		// (set) Token: 0x060029BA RID: 10682 RVA: 0x0012B388 File Offset: 0x00129588
		public bool Cancel
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
			set
			{
				this.ooo0ooOOOo_.O. = value;
			}
		}

		/// <summary>
		///  如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060029BB RID: 10683 RVA: 0x0012B394 File Offset: 0x00129594
		public Form Form
		{
			get
			{
				Form result;
				if (OO_00oOO.Tables.get_Contains(this.DataTable.Name))
				{
					result = OO_00oOO.Tables[this.DataTable.Name].Form;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0400113C RID: 4412
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400113D RID: 4413
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400113E RID: 4414
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x0400113F RID: 4415
		private object <<EMPTY_NAME>>;

		// Token: 0x04001140 RID: 4416
		private object <<EMPTY_NAME>>;

		// Token: 0x04001141 RID: 4417
		private bool <<EMPTY_NAME>>;
	}
}
