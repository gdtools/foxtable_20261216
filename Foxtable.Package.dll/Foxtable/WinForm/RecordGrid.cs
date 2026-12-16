using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid.Util.BaseControls;

namespace Foxtable.WinForm
{
	// Token: 0x020004FE RID: 1278
	[ComVisible(true)]
	[o_00__("2453")]
	public class RecordGrid : Control
	{
		// Token: 0x06005228 RID: 21032 RVA: 0x0021C57D File Offset: 0x0021A77D
		internal RecordGrid(O0_OooO_o__ A_0) : base(A_0, ControlTypeEnum.RecordGrid)
		{
			this.oO.000o_oOO. = A_0;
			A_0.BorderStyle = BorderStyleEnum.Light3D;
		}

		// Token: 0x06005229 RID: 21033 RVA: 0x0021C596 File Offset: 0x0021A796
		public void Build()
		{
			this.oO.000o_oOO..oo0.O_oOo.();
		}

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x0600522A RID: 21034 RVA: 0x0021C5A3 File Offset: 0x0021A7A3
		// (set) Token: 0x0600522B RID: 21035 RVA: 0x0021C5B0 File Offset: 0x0021A7B0
		public Table Table
		{
			get
			{
				return this.oO.000o_oOO..o0O.0oo0.;
			}
			set
			{
				this.oO.000o_oOO..o0O.0oo0.(null);
				this.oO.000o_oOO..o0O.0oo0. = value;
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x0600522C RID: 21036 RVA: 0x0021C5CA File Offset: 0x0021A7CA
		// (set) Token: 0x0600522D RID: 21037 RVA: 0x0021C5DC File Offset: 0x0021A7DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string TableName
		{
			get
			{
				return this.oO.000o_oOO..o0O.0oo0..Name;
			}
			set
			{
				this.oO.000o_oOO..o0O.0oo0..Clear();
				this.oO.000o_oOO..o0O.0oo0.(null);
				this.oO.000o_oOO..o0O.0oo0. = OO_00oOO.Tables[value];
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x0600522E RID: 21038 RVA: 0x0021C610 File Offset: 0x0021A810
		// (set) Token: 0x0600522F RID: 21039 RVA: 0x0021C62C File Offset: 0x0021A82C
		public string Columns
		{
			get
			{
				return string.Join("|", this.oO.000o_oOO..o0O.0oo0..ToArray());
			}
			set
			{
				this.oO.000o_oOO..o0O.0oo0..Clear();
				this.oO.000o_oOO..o0O.0oo0..AddRange(value.Split(new char[]
				{
					'|'
				}));
				this.oO.000o_oOO..o0O.0oo0. = true;
			}
		}

		// Token: 0x06005230 RID: 21040 RVA: 0x0021C66B File Offset: 0x0021A86B
		public void OpenDropDown()
		{
			this.oO.000o_oOO..OoO_O00o_0._.();
		}

		// Token: 0x06005231 RID: 21041 RVA: 0x0021C678 File Offset: 0x0021A878
		public void CloseDropDown()
		{
			this.oO.000o_oOO..Oo_0___.o_.();
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06005232 RID: 21042 RVA: 0x0021C685 File Offset: 0x0021A885
		public bool DroppedDown
		{
			get
			{
				return this.oO.000o_oOO..o0_.0ooo_.();
			}
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06005233 RID: 21043 RVA: 0x0021C692 File Offset: 0x0021A892
		internal O0_OooO_o__ BaseGrid
		{
			get
			{
				return this.oO.000o_oOO.;
			}
		}

		// Token: 0x06005234 RID: 21044 RVA: 0x0021C69A File Offset: 0x0021A89A
		public new void Refresh()
		{
			this.oO.000o_oOO..oO0oo._O.();
		}

		// Token: 0x040021CD RID: 8653
		private O0_OooO_o__ <<EMPTY_NAME>>;
	}
}
