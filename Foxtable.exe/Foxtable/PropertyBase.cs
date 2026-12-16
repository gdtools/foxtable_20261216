using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002C2 RID: 706
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PropertyBase
	{
		// Token: 0x060026B9 RID: 9913 RVA: 0x0011B461 File Offset: 0x00119661
		internal PropertyBase(ControlHolder A_0)
		{
			this.o0_oOo_._0O. = A_0;
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x0011B470 File Offset: 0x00119670
		internal ControlTypeEnum Type
		{
			get
			{
				return this.o0_oOo_._0O..ControlType;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x0011B47D File Offset: 0x0011967D
		// (set) Token: 0x060026BC RID: 9916 RVA: 0x0011B48C File Offset: 0x0011968C
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
		[Category("基本")]
		[MergableProperty(false)]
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

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x0011B52E File Offset: 0x0011972E
		[Browsable(false)]
		internal ControlHolder Holder
		{
			get
			{
				return this.o0_oOo_._0O.;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x060026BE RID: 9918 RVA: 0x0011B536 File Offset: 0x00119736
		// (set) Token: 0x060026BF RID: 9919 RVA: 0x0011B543 File Offset: 0x00119743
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

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x0011B551 File Offset: 0x00119751
		// (set) Token: 0x060026C1 RID: 9921 RVA: 0x0011B55E File Offset: 0x0011975E
		[Browsable(false)]
		[ooOO_0o__oO(true)]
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

		// Token: 0x04000FF6 RID: 4086
		internal ControlHolder <<EMPTY_NAME>>;
	}
}
