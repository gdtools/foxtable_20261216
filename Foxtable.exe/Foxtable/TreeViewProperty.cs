using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000429 RID: 1065
	internal class TreeViewProperty : ControlPropertyBase
	{
		// Token: 0x0600488B RID: 18571 RVA: 0x001F4BB7 File Offset: 0x001F2DB7
		public TreeViewProperty(ControlHolder A_0) : base(A_0)
		{
			this.O.o0O__OOoOo0. = (TreeView)A_0.ChildControl;
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x0600488C RID: 18572 RVA: 0x001F4BD1 File Offset: 0x001F2DD1
		// (set) Token: 0x0600488D RID: 18573 RVA: 0x001F4BDC File Offset: 0x001F2DDC
		[DisplayName("节点高度")]
		[o_oo_oOo__(3.7)]
		[Description("设置节点高度，设为0表示使用默认高度。")]
		[Category("外观")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		public int ItemHeight
		{
			get
			{
				return this.O.o0O__OOoOo0.;
			}
			set
			{
				this.O.o0O__OOoOo0. = value;
				if (value > 0)
				{
					this.O.o0O__OOoOo0..ItemHeight = value;
					return;
				}
				this.O.o0O__OOoOo0..ItemHeight = (int)Math.Ceiling((double)this.O.o0O__OOoOo0..Font.Size * 1.5);
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x0600488E RID: 18574 RVA: 0x001F4C2D File Offset: 0x001F2E2D
		// (set) Token: 0x0600488F RID: 18575 RVA: 0x001F4C3A File Offset: 0x001F2E3A
		[o_oo_oOo__(3.2)]
		[MergableProperty(true)]
		[DefaultValue(false)]
		[Category("外观")]
		[DisplayName("显示复选框")]
		public bool CheckBoxes
		{
			get
			{
				return this.O.o0O__OOoOo0..CheckBoxes;
			}
			set
			{
				this.O.o0O__OOoOo0..CheckBoxes = value;
				if (value)
				{
					this.ItemHeight = Math.Max(16, this.ItemHeight);
				}
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06004890 RID: 18576 RVA: 0x001F4C5E File Offset: 0x001F2E5E
		// (set) Token: 0x06004891 RID: 18577 RVA: 0x001F4C6B File Offset: 0x001F2E6B
		[DisplayName("显示加减号")]
		[o_oo_oOo__(3.3)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(true)]
		public bool ShowPlusMinus
		{
			get
			{
				return this.O.o0O__OOoOo0..ShowPlusMinus;
			}
			set
			{
				this.O.o0O__OOoOo0..ShowPlusMinus = value;
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06004892 RID: 18578 RVA: 0x001F4C79 File Offset: 0x001F2E79
		// (set) Token: 0x06004893 RID: 18579 RVA: 0x001F4C86 File Offset: 0x001F2E86
		[MergableProperty(true)]
		[o_oo_oOo__(3.4)]
		[DisplayName("显示节点连线")]
		[DefaultValue(true)]
		[Category("外观")]
		public bool ShowLines
		{
			get
			{
				return this.O.o0O__OOoOo0..ShowLines;
			}
			set
			{
				this.O.o0O__OOoOo0..ShowLines = value;
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06004894 RID: 18580 RVA: 0x001F4C94 File Offset: 0x001F2E94
		// (set) Token: 0x06004895 RID: 18581 RVA: 0x001F4C9C File Offset: 0x001F2E9C
		[DisplayName("节点图标")]
		[MergableProperty(true)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.5)]
		[Category("外观")]
		public string ImageFile
		{
			get
			{
				return this.O0OO00.0_.;
			}
			set
			{
				if (Operators.CompareString(this.O.o0O__OOoOo0..SelectedImageKey, this.O.o0O__OOoOo0..ImageKey, true) == 0 && Operators.CompareString(this.oO__0_o._., "", true) == 0)
				{
					this.O.o0O__OOoOo0..SelectedImageKey = "";
				}
				this.O.o0O__OOoOo0..ImageKey = "";
				if (Operators.CompareString(this.O0OO00.0_., value, true) != 0 && Operators.CompareString(this.O0OO00.0_., "", true) > 0 && !O_0_OoOoO.O__o0O__oO._.(this.O.o0O__OOoOo0., this.O.o0O__OOoOo0..Nodes, this.O0OO00.0_.))
				{
					this.O.o0O__OOoOo0..ImageList.Images.RemoveByKey(this.ImageFile);
				}
				this.O0OO00.0_. = value;
				this.SetImageKey();
			}
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06004896 RID: 18582 RVA: 0x001F4D63 File Offset: 0x001F2F63
		// (set) Token: 0x06004897 RID: 18583 RVA: 0x001F4D6C File Offset: 0x001F2F6C
		[DisplayName("选定图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[o_oo_oOo__(3.6)]
		[Description("在选定节点处显示的图像。")]
		[Category("外观")]
		public string SelectedImageFile
		{
			get
			{
				return this.oO__0_o._.;
			}
			set
			{
				if (Operators.CompareString(this.O.o0O__OOoOo0..ImageKey, this.O.o0O__OOoOo0..SelectedImageKey, true) == 0 && Operators.CompareString(this.O0OO00.0_., "", true) == 0)
				{
					this.O.o0O__OOoOo0..ImageKey = "";
				}
				this.O.o0O__OOoOo0..SelectedImageKey = "";
				if (Operators.CompareString(this.oO__0_o._., value, true) != 0 && Operators.CompareString(this.oO__0_o._., "", true) > 0 && !O_0_OoOoO.O__o0O__oO._.(this.O.o0O__OOoOo0., this.O.o0O__OOoOo0..Nodes, this.oO__0_o._.))
				{
					this.O.o0O__OOoOo0..ImageList.Images.RemoveByKey(this.SelectedImageFile);
				}
				this.oO__0_o._. = value;
				this.SetImageKey();
			}
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x001F4E34 File Offset: 0x001F3034
		private void SetImageKey()
		{
			if (Operators.CompareString(this.ImageFile, "", true) > 0 || Operators.CompareString(this.SelectedImageFile, "", true) > 0)
			{
				ImageList imageList;
				if (this.O.o0O__OOoOo0..ImageList == null)
				{
					imageList = new ImageList();
					this.O.o0O__OOoOo0..ImageList = imageList;
				}
				else
				{
					imageList = this.O.o0O__OOoOo0..ImageList;
				}
				if (Operators.CompareString(this.ImageFile, "", true) > 0 && !imageList.Images.Keys.Contains(this.ImageFile))
				{
					Image image = OO_00oOO.GetImage(this.ImageFile);
					if (image != null)
					{
						imageList.Images.Add(this.ImageFile, image);
					}
				}
				if (Operators.CompareString(this.SelectedImageFile, "", true) > 0 && !imageList.Images.Keys.Contains(this.SelectedImageFile))
				{
					Image image2 = OO_00oOO.GetImage(this.SelectedImageFile);
					if (image2 != null)
					{
						imageList.Images.Add(this.SelectedImageFile, image2);
					}
				}
				if (Operators.CompareString(this.ImageFile, "", true) > 0)
				{
					this.O.o0O__OOoOo0..ImageKey = this.ImageFile;
				}
				else if (Operators.CompareString(this.SelectedImageFile, "", true) > 0)
				{
					this.O.o0O__OOoOo0..ImageKey = this.SelectedImageFile;
				}
				else
				{
					this.O.o0O__OOoOo0..ImageKey = string.Empty;
				}
				if (Operators.CompareString(this.SelectedImageFile, "", true) > 0)
				{
					this.O.o0O__OOoOo0..SelectedImageKey = this.SelectedImageFile;
				}
				else if (Operators.CompareString(this.ImageFile, "", true) > 0)
				{
					this.O.o0O__OOoOo0..SelectedImageKey = this.ImageFile;
				}
				else
				{
					this.O.o0O__OOoOo0..SelectedImageKey = string.Empty;
				}
				if (this.O.o0O__OOoOo0..ImageList != null && this.O.o0O__OOoOo0..ImageList.Images.Count == 0)
				{
					this.O.o0O__OOoOo0..ImageList = null;
				}
			}
			else
			{
				this.O.o0O__OOoOo0..ImageKey = string.Empty;
				this.O.o0O__OOoOo0..SelectedImageKey = string.Empty;
				if (this.O.o0O__OOoOo0..ImageList != null && this.O.o0O__OOoOo0..ImageList.Images.Count == 0)
				{
					this.O.o0O__OOoOo0..ImageList = null;
					return;
				}
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06004899 RID: 18585 RVA: 0x001F5075 File Offset: 0x001F3275
		// (set) Token: 0x0600489A RID: 18586 RVA: 0x001F5087 File Offset: 0x001F3287
		[DisplayName("节点名称")]
		[ooOO_0o__oO(true)]
		[Category("选定节点")]
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		public string NodeName
		{
			get
			{
				return this.O.o0O__OOoOo0..SelectedNode.Name;
			}
			set
			{
				this.O.o0O__OOoOo0..SelectedNode.Name = value;
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x0600489B RID: 18587 RVA: 0x001F509C File Offset: 0x001F329C
		// (set) Token: 0x0600489C RID: 18588 RVA: 0x001F50CC File Offset: 0x001F32CC
		[DisplayName("节点文本")]
		[ooOO_0o__oO(true)]
		[Category("选定节点")]
		[o_oo_oOo__(1.8)]
		[MergableProperty(false)]
		public string NodeText
		{
			get
			{
				string result;
				if (this.O.o0O__OOoOo0..SelectedNode == null)
				{
					result = null;
				}
				else
				{
					result = this.O.o0O__OOoOo0..SelectedNode.Text;
				}
				return result;
			}
			set
			{
				if (this.O.o0O__OOoOo0..SelectedNode != null)
				{
					this.O.o0O__OOoOo0..SelectedNode.Text = value;
				}
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x0600489D RID: 18589 RVA: 0x001F50EC File Offset: 0x001F32EC
		// (set) Token: 0x0600489E RID: 18590 RVA: 0x001F50FE File Offset: 0x001F32FE
		[o_oo_oOo__(1.9)]
		[Category("选定节点")]
		[DisplayName("选中节点")]
		[ooOO_0o__oO(true)]
		[MergableProperty(false)]
		[Browsable(false)]
		public bool NodeChecked
		{
			get
			{
				return this.O.o0O__OOoOo0..SelectedNode.Checked;
			}
			set
			{
				this.O.o0O__OOoOo0..SelectedNode.Checked = value;
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x0600489F RID: 18591 RVA: 0x001F5111 File Offset: 0x001F3311
		// (set) Token: 0x060048A0 RID: 18592 RVA: 0x001F5123 File Offset: 0x001F3323
		[MergableProperty(false)]
		[ooOO_0o__oO(true)]
		[DisplayName("节点提示")]
		[Category("选定节点")]
		[o_oo_oOo__(2.0)]
		public string NodeTooltip
		{
			get
			{
				return this.O.o0O__OOoOo0..SelectedNode.ToolTipText;
			}
			set
			{
				this.O.o0O__OOoOo0..SelectedNode.ToolTipText = value;
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x060048A1 RID: 18593 RVA: 0x001F5136 File Offset: 0x001F3336
		// (set) Token: 0x060048A2 RID: 18594 RVA: 0x001F514D File Offset: 0x001F334D
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("节点图标")]
		[ooOO_0o__oO(true)]
		[MergableProperty(false)]
		[Category("选定节点")]
		[o_oo_oOo__(3.0)]
		public string NodeImageFile
		{
			get
			{
				return ((oOOoO_)this.O.o0O__OOoOo0..SelectedNode).ImageFile;
			}
			set
			{
				((oOOoO_)this.O.o0O__OOoOo0..SelectedNode).ImageFile = value;
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x060048A3 RID: 18595 RVA: 0x001F5165 File Offset: 0x001F3365
		// (set) Token: 0x060048A4 RID: 18596 RVA: 0x001F517C File Offset: 0x001F337C
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("选定节点")]
		[o_oo_oOo__(4.0)]
		[DisplayName("选定图标")]
		[MergableProperty(false)]
		[Description("节点处于选中状态时在该节点中显示的图像")]
		[ooOO_0o__oO(true)]
		public string NodeSelectedImageFile
		{
			get
			{
				return ((oOOoO_)this.O.o0O__OOoOo0..SelectedNode).o0_0.0_0O_o.();
			}
			set
			{
				((oOOoO_)this.O.o0O__OOoOo0..SelectedNode).o_.o0o.(value);
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x060048A5 RID: 18597 RVA: 0x001F5194 File Offset: 0x001F3394
		// (set) Token: 0x060048A6 RID: 18598 RVA: 0x001F51A6 File Offset: 0x001F33A6
		[Category("选定节点")]
		[MergableProperty(false)]
		[ooOO_0o__oO(true)]
		[DisplayName("背景颜色")]
		[o_oo_oOo__(6.0)]
		public Color NodeBackColor
		{
			get
			{
				return this.O.o0O__OOoOo0..SelectedNode.BackColor;
			}
			set
			{
				this.O.o0O__OOoOo0..SelectedNode.BackColor = value;
			}
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x060048A7 RID: 18599 RVA: 0x001F51B9 File Offset: 0x001F33B9
		// (set) Token: 0x060048A8 RID: 18600 RVA: 0x001F51CB File Offset: 0x001F33CB
		[DisplayName("字体颜色")]
		[MergableProperty(false)]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(7.0)]
		[Category("选定节点")]
		public Color NodeForeColor
		{
			get
			{
				return this.O.o0O__OOoOo0..SelectedNode.ForeColor;
			}
			set
			{
				this.O.o0O__OOoOo0..SelectedNode.ForeColor = value;
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x060048A9 RID: 18601 RVA: 0x001F51DE File Offset: 0x001F33DE
		// (set) Token: 0x060048AA RID: 18602 RVA: 0x001F51E6 File Offset: 0x001F33E6
		[Description("选定节点后执行")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0918")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString AfterSelectNode
		{
			get
			{
				return this.Ooo_.O0_oooO_.;
			}
			set
			{
				this.Ooo_.O0_oooO_. = value;
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x060048AB RID: 18603 RVA: 0x001F51EF File Offset: 0x001F33EF
		// (set) Token: 0x060048AC RID: 18604 RVA: 0x001F51F7 File Offset: 0x001F33F7
		[Category("事件")]
		[o_00__("0919")]
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选定节点前执行")]
		[O0_O0O(true)]
		public EventString BeforeSelectNode
		{
			get
			{
				return this.o_0o_oO.0_o0.;
			}
			set
			{
				this.o_0o_oO.0_o0. = value;
			}
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x060048AD RID: 18605 RVA: 0x001F5200 File Offset: 0x001F3400
		// (set) Token: 0x060048AE RID: 18606 RVA: 0x001F5208 File Offset: 0x001F3408
		[o_00__("1310")]
		[Category("事件")]
		[Description("展开节点后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.3)]
		public EventString AfterExpandNode
		{
			get
			{
				return this.o__.0oOooOO.;
			}
			set
			{
				this.o__.0oOooOO. = value;
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x060048AF RID: 18607 RVA: 0x001F5211 File Offset: 0x001F3411
		// (set) Token: 0x060048B0 RID: 18608 RVA: 0x001F5219 File Offset: 0x001F3419
		[o_00__("1310")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("收缩节点后执行")]
		[o_oo_oOo__(0.31)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString AfterCollapseNode
		{
			get
			{
				return this.o_O00O.o.;
			}
			set
			{
				this.o_O00O.o. = value;
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x060048B1 RID: 18609 RVA: 0x001F5222 File Offset: 0x001F3422
		// (set) Token: 0x060048B2 RID: 18610 RVA: 0x001F522A File Offset: 0x001F342A
		[o_00__("1311")]
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("展开节前执行")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString BeforeExpandNode
		{
			get
			{
				return this.Oo.0ooo0.;
			}
			set
			{
				this.Oo.0ooo0. = value;
			}
		}

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x060048B3 RID: 18611 RVA: 0x001F5233 File Offset: 0x001F3433
		// (set) Token: 0x060048B4 RID: 18612 RVA: 0x001F523B File Offset: 0x001F343B
		[o_00__("1947")]
		[Category("事件")]
		[o_oo_oOo__(0.41)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("改变节点复选框状态后执行")]
		[O0_O0O(true)]
		public EventString AfterCheckNode
		{
			get
			{
				return this.oo_._00oo_0.;
			}
			set
			{
				this.oo_._00oo_0. = value;
			}
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x060048B5 RID: 18613 RVA: 0x001F5244 File Offset: 0x001F3444
		// (set) Token: 0x060048B6 RID: 18614 RVA: 0x001F524C File Offset: 0x001F344C
		[o_00__("0885")]
		[Description("单击节点后执行")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.5)]
		public EventString NodeMouseClick
		{
			get
			{
				return this.O.o0O__OOoOo0.;
			}
			set
			{
				this.O.o0O__OOoOo0. = value;
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x060048B7 RID: 18615 RVA: 0x001F5255 File Offset: 0x001F3455
		// (set) Token: 0x060048B8 RID: 18616 RVA: 0x001F525D File Offset: 0x001F345D
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2396")]
		[o_oo_oOo__(0.5)]
		[Description("编辑节点标题后执行")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString AfterEditNode
		{
			get
			{
				return this.o_0_0._0Oo.;
			}
			set
			{
				this.o_0_0._0Oo. = value;
			}
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x060048B9 RID: 18617 RVA: 0x001F5266 File Offset: 0x001F3466
		// (set) Token: 0x060048BA RID: 18618 RVA: 0x001F526E File Offset: 0x001F346E
		[Description("编辑节点标题前执行")]
		[Category("事件")]
		[o_00__("2404")]
		[o_oo_oOo__(0.5)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString BeforeEditNode
		{
			get
			{
				return this.OOo._0OO0Oo___.;
			}
			set
			{
				this.OOo._0OO0Oo___. = value;
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x060048BB RID: 18619 RVA: 0x001F5277 File Offset: 0x001F3477
		// (set) Token: 0x060048BC RID: 18620 RVA: 0x001F527F File Offset: 0x001F347F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.6)]
		[Description("双击节点后执行")]
		[o_00__("0886")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString NodeMouseDoubleClick
		{
			get
			{
				return this.oO__0_o._.;
			}
			set
			{
				this.oO__0_o._. = value;
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x060048BD RID: 18621 RVA: 0x001F5288 File Offset: 0x001F3488
		// (set) Token: 0x060048BE RID: 18622 RVA: 0x001F5290 File Offset: 0x001F3490
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("鼠标停留在某一节点后执行")]
		[Category("事件")]
		[o_00__("0920")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.7)]
		public EventString NodeMouseHover
		{
			get
			{
				return this.o.0OO_O_0.;
			}
			set
			{
				this.o.0OO_O_0. = value;
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x060048BF RID: 18623 RVA: 0x001F529C File Offset: 0x001F349C
		// (set) Token: 0x060048C0 RID: 18624 RVA: 0x001F52C0 File Offset: 0x001F34C0
		[Browsable(false)]
		public string NodesSettingString
		{
			get
			{
				string result = null;
				O_0_OoOoO.oo_._0o.(this.O.o0O__OOoOo0..Nodes, ref result);
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) != 0)
				{
					string[] array = value.Split(new char[]
					{
						'\f'
					});
					TreeNodeCollection nodes = this.O.o0O__OOoOo0..Nodes;
					oOOoO_ oOOoO_ = null;
					foreach (string text in array)
					{
						if (Operators.CompareString(text, "Inner", true) == 0)
						{
							nodes = oOOoO_.Nodes;
						}
						else if (Operators.CompareString(text, "Outer", true) == 0)
						{
							if (nodes[0].Parent.Parent == null)
							{
								nodes = this.O.o0O__OOoOo0..Nodes;
							}
							else
							{
								nodes = nodes[0].Parent.Parent.Nodes;
							}
						}
						else
						{
							oOOoO_ = new oOOoO_();
							nodes.Add(oOOoO_);
							O__OO0__O.oO_OO0.OOoOO.(new CustomTreeNodeProperty(oOOoO_), text, '\t');
						}
					}
				}
			}
		}

		// Token: 0x04001D41 RID: 7489
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04001D42 RID: 7490
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D43 RID: 7491
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D44 RID: 7492
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D45 RID: 7493
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D46 RID: 7494
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D47 RID: 7495
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D48 RID: 7496
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D49 RID: 7497
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D4A RID: 7498
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D4B RID: 7499
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D4C RID: 7500
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D4D RID: 7501
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D4E RID: 7502
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D4F RID: 7503
		private int <<EMPTY_NAME>>;
	}
}
