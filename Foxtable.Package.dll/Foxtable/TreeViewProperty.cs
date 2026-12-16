using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000419 RID: 1049
	internal class TreeViewProperty : ControlPropertyBase
	{
		// Token: 0x060045DC RID: 17884 RVA: 0x001C4ECB File Offset: 0x001C30CB
		public TreeViewProperty(ControlHolder A_0) : base(A_0)
		{
			this.O.o0O__OOoOo0. = (TreeView)A_0.ChildControl;
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060045DD RID: 17885 RVA: 0x001C4EE5 File Offset: 0x001C30E5
		// (set) Token: 0x060045DE RID: 17886 RVA: 0x001C4EF0 File Offset: 0x001C30F0
		[Category("外观")]
		[DisplayName("节点高度")]
		[Description("设置节点高度，设为0表示使用默认高度。")]
		[MergableProperty(true)]
		[o_oo_oOo__(3.7)]
		[DefaultValue(0)]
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

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x060045DF RID: 17887 RVA: 0x001C4F41 File Offset: 0x001C3141
		// (set) Token: 0x060045E0 RID: 17888 RVA: 0x001C4F4E File Offset: 0x001C314E
		[o_oo_oOo__(3.2)]
		[MergableProperty(true)]
		[DisplayName("显示复选框")]
		[Category("外观")]
		[DefaultValue(false)]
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

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x060045E1 RID: 17889 RVA: 0x001C4F72 File Offset: 0x001C3172
		// (set) Token: 0x060045E2 RID: 17890 RVA: 0x001C4F7F File Offset: 0x001C317F
		[o_oo_oOo__(3.3)]
		[DefaultValue(true)]
		[DisplayName("显示加减号")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x060045E3 RID: 17891 RVA: 0x001C4F8D File Offset: 0x001C318D
		// (set) Token: 0x060045E4 RID: 17892 RVA: 0x001C4F9A File Offset: 0x001C319A
		[o_oo_oOo__(3.4)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(true)]
		[DisplayName("显示节点连线")]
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

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x001C4FA8 File Offset: 0x001C31A8
		// (set) Token: 0x060045E6 RID: 17894 RVA: 0x001C4FB0 File Offset: 0x001C31B0
		[o_oo_oOo__(3.5)]
		[DisplayName("节点图标")]
		[Category("外观")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[MergableProperty(true)]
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

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x060045E7 RID: 17895 RVA: 0x001C5077 File Offset: 0x001C3277
		// (set) Token: 0x060045E8 RID: 17896 RVA: 0x001C5080 File Offset: 0x001C3280
		[DisplayName("选定图标")]
		[o_oo_oOo__(3.6)]
		[Category("外观")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[Description("在选定节点处显示的图像。")]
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

		// Token: 0x060045E9 RID: 17897 RVA: 0x001C5148 File Offset: 0x001C3348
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

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x001C5389 File Offset: 0x001C3589
		// (set) Token: 0x060045EB RID: 17899 RVA: 0x001C539B File Offset: 0x001C359B
		[ooOO_0o__oO(true)]
		[MergableProperty(false)]
		[DisplayName("节点名称")]
		[Category("选定节点")]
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

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x060045EC RID: 17900 RVA: 0x001C53B0 File Offset: 0x001C35B0
		// (set) Token: 0x060045ED RID: 17901 RVA: 0x001C53E0 File Offset: 0x001C35E0
		[ooOO_0o__oO(true)]
		[Category("选定节点")]
		[DisplayName("节点文本")]
		[MergableProperty(false)]
		[o_oo_oOo__(1.8)]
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

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x060045EE RID: 17902 RVA: 0x001C5400 File Offset: 0x001C3600
		// (set) Token: 0x060045EF RID: 17903 RVA: 0x001C5412 File Offset: 0x001C3612
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		[Category("选定节点")]
		[MergableProperty(false)]
		[DisplayName("选中节点")]
		[o_oo_oOo__(1.9)]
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

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x060045F0 RID: 17904 RVA: 0x001C5425 File Offset: 0x001C3625
		// (set) Token: 0x060045F1 RID: 17905 RVA: 0x001C5437 File Offset: 0x001C3637
		[ooOO_0o__oO(true)]
		[Category("选定节点")]
		[MergableProperty(false)]
		[DisplayName("节点提示")]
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

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x060045F2 RID: 17906 RVA: 0x001C544A File Offset: 0x001C364A
		// (set) Token: 0x060045F3 RID: 17907 RVA: 0x001C5461 File Offset: 0x001C3661
		[MergableProperty(false)]
		[DisplayName("节点图标")]
		[Category("选定节点")]
		[ooOO_0o__oO(true)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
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

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x060045F4 RID: 17908 RVA: 0x001C5479 File Offset: 0x001C3679
		// (set) Token: 0x060045F5 RID: 17909 RVA: 0x001C5490 File Offset: 0x001C3690
		[Description("节点处于选中状态时在该节点中显示的图像")]
		[Category("选定节点")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[ooOO_0o__oO(true)]
		[MergableProperty(false)]
		[DisplayName("选定图标")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x060045F6 RID: 17910 RVA: 0x001C54A8 File Offset: 0x001C36A8
		// (set) Token: 0x060045F7 RID: 17911 RVA: 0x001C54BA File Offset: 0x001C36BA
		[DisplayName("背景颜色")]
		[ooOO_0o__oO(true)]
		[Category("选定节点")]
		[MergableProperty(false)]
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

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x060045F8 RID: 17912 RVA: 0x001C54CD File Offset: 0x001C36CD
		// (set) Token: 0x060045F9 RID: 17913 RVA: 0x001C54DF File Offset: 0x001C36DF
		[ooOO_0o__oO(true)]
		[MergableProperty(false)]
		[DisplayName("字体颜色")]
		[Category("选定节点")]
		[o_oo_oOo__(7.0)]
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

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x060045FA RID: 17914 RVA: 0x001C54F2 File Offset: 0x001C36F2
		// (set) Token: 0x060045FB RID: 17915 RVA: 0x001C54FA File Offset: 0x001C36FA
		[o_00__("0918")]
		[Description("选定节点后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x060045FC RID: 17916 RVA: 0x001C5503 File Offset: 0x001C3703
		// (set) Token: 0x060045FD RID: 17917 RVA: 0x001C550B File Offset: 0x001C370B
		[o_00__("0919")]
		[Description("选定节点前执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x060045FE RID: 17918 RVA: 0x001C5514 File Offset: 0x001C3714
		// (set) Token: 0x060045FF RID: 17919 RVA: 0x001C551C File Offset: 0x001C371C
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("展开节点后执行")]
		[o_00__("1310")]
		[Category("事件")]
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

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06004600 RID: 17920 RVA: 0x001C5525 File Offset: 0x001C3725
		// (set) Token: 0x06004601 RID: 17921 RVA: 0x001C552D File Offset: 0x001C372D
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("收缩节点后执行")]
		[o_00__("1310")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.31)]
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

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06004602 RID: 17922 RVA: 0x001C5536 File Offset: 0x001C3736
		// (set) Token: 0x06004603 RID: 17923 RVA: 0x001C553E File Offset: 0x001C373E
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1311")]
		[Category("事件")]
		[Description("展开节前执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.4)]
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

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06004604 RID: 17924 RVA: 0x001C5547 File Offset: 0x001C3747
		// (set) Token: 0x06004605 RID: 17925 RVA: 0x001C554F File Offset: 0x001C374F
		[Description("改变节点复选框状态后执行")]
		[o_00__("1947")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.41)]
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

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x001C5558 File Offset: 0x001C3758
		// (set) Token: 0x06004607 RID: 17927 RVA: 0x001C5560 File Offset: 0x001C3760
		[o_00__("0885")]
		[Category("事件")]
		[Description("单击节点后执行")]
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

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06004608 RID: 17928 RVA: 0x001C5569 File Offset: 0x001C3769
		// (set) Token: 0x06004609 RID: 17929 RVA: 0x001C5571 File Offset: 0x001C3771
		[o_00__("2396")]
		[Category("事件")]
		[Description("编辑节点标题后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.5)]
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

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x0600460A RID: 17930 RVA: 0x001C557A File Offset: 0x001C377A
		// (set) Token: 0x0600460B RID: 17931 RVA: 0x001C5582 File Offset: 0x001C3782
		[o_00__("2404")]
		[Category("事件")]
		[Description("编辑节点标题前执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.5)]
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

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x0600460C RID: 17932 RVA: 0x001C558B File Offset: 0x001C378B
		// (set) Token: 0x0600460D RID: 17933 RVA: 0x001C5593 File Offset: 0x001C3793
		[o_00__("0886")]
		[Category("事件")]
		[Description("双击节点后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.6)]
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

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x0600460E RID: 17934 RVA: 0x001C559C File Offset: 0x001C379C
		// (set) Token: 0x0600460F RID: 17935 RVA: 0x001C55A4 File Offset: 0x001C37A4
		[o_00__("0920")]
		[Description("鼠标停留在某一节点后执行")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06004610 RID: 17936 RVA: 0x001C55B0 File Offset: 0x001C37B0
		// (set) Token: 0x06004611 RID: 17937 RVA: 0x001C55D4 File Offset: 0x001C37D4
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

		// Token: 0x04001C6C RID: 7276
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04001C6D RID: 7277
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6E RID: 7278
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6F RID: 7279
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C70 RID: 7280
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C71 RID: 7281
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C72 RID: 7282
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C73 RID: 7283
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C74 RID: 7284
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C75 RID: 7285
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C76 RID: 7286
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C77 RID: 7287
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C78 RID: 7288
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C79 RID: 7289
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C7A RID: 7290
		private int <<EMPTY_NAME>>;
	}
}
