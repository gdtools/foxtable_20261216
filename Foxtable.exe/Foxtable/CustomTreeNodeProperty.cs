using System;
using System.ComponentModel;
using System.Drawing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000412 RID: 1042
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CustomTreeNodeProperty
	{
		// Token: 0x0600454F RID: 17743 RVA: 0x001F1C94 File Offset: 0x001EFE94
		internal CustomTreeNodeProperty(oOOoO_ A_0)
		{
			this.oO0_.oo_o. = A_0;
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06004550 RID: 17744 RVA: 0x001F1CA3 File Offset: 0x001EFEA3
		// (set) Token: 0x06004551 RID: 17745 RVA: 0x001F1CB0 File Offset: 0x001EFEB0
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

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06004552 RID: 17746 RVA: 0x001F1CC0 File Offset: 0x001EFEC0
		// (set) Token: 0x06004553 RID: 17747 RVA: 0x001F1CE6 File Offset: 0x001EFEE6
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

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06004554 RID: 17748 RVA: 0x001F1CFC File Offset: 0x001EFEFC
		// (set) Token: 0x06004555 RID: 17749 RVA: 0x001F1D09 File Offset: 0x001EFF09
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

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06004556 RID: 17750 RVA: 0x001F1D17 File Offset: 0x001EFF17
		// (set) Token: 0x06004557 RID: 17751 RVA: 0x001F1D24 File Offset: 0x001EFF24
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

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06004558 RID: 17752 RVA: 0x001F1D32 File Offset: 0x001EFF32
		// (set) Token: 0x06004559 RID: 17753 RVA: 0x001F1D3F File Offset: 0x001EFF3F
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

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x0600455A RID: 17754 RVA: 0x001F1D4D File Offset: 0x001EFF4D
		// (set) Token: 0x0600455B RID: 17755 RVA: 0x001F1D5A File Offset: 0x001EFF5A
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

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x0600455C RID: 17756 RVA: 0x001F1D7C File Offset: 0x001EFF7C
		// (set) Token: 0x0600455D RID: 17757 RVA: 0x001F1D89 File Offset: 0x001EFF89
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

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x0600455E RID: 17758 RVA: 0x001F1DAC File Offset: 0x001EFFAC
		// (set) Token: 0x0600455F RID: 17759 RVA: 0x001F1DE0 File Offset: 0x001EFFE0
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

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06004560 RID: 17760 RVA: 0x001F1DEE File Offset: 0x001EFFEE
		// (set) Token: 0x06004561 RID: 17761 RVA: 0x001F1DFB File Offset: 0x001EFFFB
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

		// Token: 0x04001C23 RID: 7203
		internal oOOoO_ <<EMPTY_NAME>>;
	}
}
