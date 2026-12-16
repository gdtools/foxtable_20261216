using System;
using System.ComponentModel;
using System.Drawing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000402 RID: 1026
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CustomTreeNodeProperty
	{
		// Token: 0x060042A0 RID: 17056 RVA: 0x001C1FA8 File Offset: 0x001C01A8
		internal CustomTreeNodeProperty(oOOoO_ A_0)
		{
			this.oO0_.oo_o. = A_0;
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x060042A1 RID: 17057 RVA: 0x001C1FB7 File Offset: 0x001C01B7
		// (set) Token: 0x060042A2 RID: 17058 RVA: 0x001C1FC4 File Offset: 0x001C01C4
		[DefaultValue("")]
		public string Name
		{
			get
			{
				return this.oO0_.oo_o..Name;
			}
			set
			{
				this.oO0_.oo_o..Name = value;
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x060042A3 RID: 17059 RVA: 0x001C1FD4 File Offset: 0x001C01D4
		// (set) Token: 0x060042A4 RID: 17060 RVA: 0x001C1FFA File Offset: 0x001C01FA
		[DefaultValue("")]
		public string Text
		{
			get
			{
				string result;
				if (this.oO0_.oo_o. == null)
				{
					result = null;
				}
				else
				{
					result = this.oO0_.oo_o..Text;
				}
				return result;
			}
			set
			{
				if (this.oO0_.oo_o. != null)
				{
					this.oO0_.oo_o..Text = value;
				}
			}
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x060042A5 RID: 17061 RVA: 0x001C2010 File Offset: 0x001C0210
		// (set) Token: 0x060042A6 RID: 17062 RVA: 0x001C201D File Offset: 0x001C021D
		[DefaultValue("")]
		public string Tooltip
		{
			get
			{
				return this.oO0_.oo_o..ToolTipText;
			}
			set
			{
				this.oO0_.oo_o..ToolTipText = value;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x060042A7 RID: 17063 RVA: 0x001C202B File Offset: 0x001C022B
		// (set) Token: 0x060042A8 RID: 17064 RVA: 0x001C2038 File Offset: 0x001C0238
		public string ImageFile
		{
			get
			{
				return this.oO0_.oo_o..ImageFile;
			}
			set
			{
				this.oO0_.oo_o..ImageFile = value;
			}
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x060042A9 RID: 17065 RVA: 0x001C2046 File Offset: 0x001C0246
		// (set) Token: 0x060042AA RID: 17066 RVA: 0x001C2053 File Offset: 0x001C0253
		public string NodeSelectedImageFile
		{
			get
			{
				return this.oO0_.oo_o..o0_0.0_0O_o.();
			}
			set
			{
				this.oO0_.oo_o..o_.o0o.(value);
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x060042AB RID: 17067 RVA: 0x001C2061 File Offset: 0x001C0261
		// (set) Token: 0x060042AC RID: 17068 RVA: 0x001C206E File Offset: 0x001C026E
		public Color Backcolor
		{
			get
			{
				return this.oO0_.oo_o..BackColor;
			}
			set
			{
				if (Operators.CompareString(value.Name, "0", true) != 0)
				{
					this.oO0_.oo_o..BackColor = value;
				}
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x060042AD RID: 17069 RVA: 0x001C2090 File Offset: 0x001C0290
		// (set) Token: 0x060042AE RID: 17070 RVA: 0x001C209D File Offset: 0x001C029D
		public Color ForeColor
		{
			get
			{
				return this.oO0_.oo_o..ForeColor;
			}
			set
			{
				if (Operators.CompareString(value.Name, "0", true) != 0)
				{
					this.oO0_.oo_o..ForeColor = value;
				}
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x060042AF RID: 17071 RVA: 0x001C20C0 File Offset: 0x001C02C0
		// (set) Token: 0x060042B0 RID: 17072 RVA: 0x001C20F4 File Offset: 0x001C02F4
		[DefaultValue("")]
		public string Tag
		{
			get
			{
				string result;
				if (this.oO0_.oo_o..Tag == null)
				{
					result = "";
				}
				else
				{
					result = this.oO0_.oo_o..Tag.ToString();
				}
				return result;
			}
			set
			{
				this.oO0_.oo_o..Tag = value;
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x060042B1 RID: 17073 RVA: 0x001C2102 File Offset: 0x001C0302
		// (set) Token: 0x060042B2 RID: 17074 RVA: 0x001C210F File Offset: 0x001C030F
		[DefaultValue(false)]
		public bool Checked
		{
			get
			{
				return this.oO0_.oo_o..Checked;
			}
			set
			{
				this.oO0_.oo_o..Checked = value;
			}
		}

		// Token: 0x04001B4E RID: 6990
		internal oOOoO_ <<EMPTY_NAME>>;
	}
}
