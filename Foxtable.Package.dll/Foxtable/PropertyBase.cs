using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002B2 RID: 690
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PropertyBase
	{
		// Token: 0x06002495 RID: 9365 RVA: 0x000FB8D1 File Offset: 0x000F9AD1
		internal PropertyBase(ControlHolder A_0)
		{
			this.o0_oOo_._0O. = A_0;
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002496 RID: 9366 RVA: 0x000FB8E0 File Offset: 0x000F9AE0
		internal ControlTypeEnum Type
		{
			get
			{
				return this.o0_oOo_._0O..ControlType;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x000FB8ED File Offset: 0x000F9AED
		// (set) Token: 0x06002498 RID: 9368 RVA: 0x000FB8FC File Offset: 0x000F9AFC
		[MergableProperty(false)]
		[DisplayName("名称")]
		[Category("基本")]
		[o_oo_oOo__(1.0)]
		public virtual string Name
		{
			get
			{
				return this.o0_oOo_._0O..Name;
			}
			set
			{
				if (Operators.CompareString(value, this.Name, true) != 0)
				{
					if (this.o0_oOo_._0O..FindForm() != null && Operators.CompareString(this.o0_oOo_._0O..Name, "copyingtemp", true) != 0 && ((o\u3002\u3002\u3002\u3002\u3000\u3002)this.o0_oOo_._0O..FindForm()).o_.0_oo_.(this.o0_oOo_._0O..FindForm().Controls, value))
					{
						MessageBox.Show("无效属性值，同名的对象已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					this.o0_oOo_._0O..Name = value;
					this.o0_oOo_._0O..DataRow["Name"] = value;
				}
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x000FB99E File Offset: 0x000F9B9E
		[Browsable(false)]
		internal ControlHolder Holder
		{
			get
			{
				return this.o0_oOo_._0O.;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x0600249A RID: 9370 RVA: 0x000FB9A6 File Offset: 0x000F9BA6
		// (set) Token: 0x0600249B RID: 9371 RVA: 0x000FB9B3 File Offset: 0x000F9BB3
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public Size Size
		{
			get
			{
				return this.o0_oOo_._0O..Size;
			}
			set
			{
				this.o0_oOo_._0O..Size = value;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x0600249C RID: 9372 RVA: 0x000FB9C1 File Offset: 0x000F9BC1
		// (set) Token: 0x0600249D RID: 9373 RVA: 0x000FB9CE File Offset: 0x000F9BCE
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public Point Location
		{
			get
			{
				return this.o0_oOo_._0O..Location;
			}
			set
			{
				this.o0_oOo_._0O..Location = value;
			}
		}

		// Token: 0x04000F11 RID: 3857
		internal ControlHolder <<EMPTY_NAME>>;
	}
}
