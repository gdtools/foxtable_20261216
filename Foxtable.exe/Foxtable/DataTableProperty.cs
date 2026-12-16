using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000335 RID: 821
	[O000o00("Table")]
	internal class DataTableProperty
	{
		// Token: 0x06002E7C RID: 11900 RVA: 0x0015109C File Offset: 0x0014F29C
		public DataTableProperty(DataTable A_0)
		{
			this.o.Oo. = A_0;
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x001510AB File Offset: 0x0014F2AB
		public DataTableProperty()
		{
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x001510B3 File Offset: 0x0014F2B3
		// (set) Token: 0x06002E7F RID: 11903 RVA: 0x001510C0 File Offset: 0x0014F2C0
		[Browsable(false)]
		public string Caption
		{
			get
			{
				return this.o.Oo..Caption;
			}
			set
			{
				this.o.Oo..Caption = value;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x001510CE File Offset: 0x0014F2CE
		// (set) Token: 0x06002E81 RID: 11905 RVA: 0x001510DB File Offset: 0x0014F2DB
		[Browsable(false)]
		public string AsmCrcString
		{
			get
			{
				return this.o.Oo..frd_AsmCrcString;
			}
			set
			{
				this.o.Oo..frd_AsmCrcString = value;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x001510E9 File Offset: 0x0014F2E9
		// (set) Token: 0x06002E83 RID: 11907 RVA: 0x001510F1 File Offset: 0x0014F2F1
		[o_00__("0605")]
		[Description("进入单元格，准备编辑的时候执行。")]
		[Category("A.编辑")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		public EventString PrepareEdit
		{
			get
			{
				return this.o.Oo.;
			}
			set
			{
				this.o.Oo. = value;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06002E84 RID: 11908 RVA: 0x001510FA File Offset: 0x0014F2FA
		// (set) Token: 0x06002E85 RID: 11909 RVA: 0x00151102 File Offset: 0x0014F302
		[o_00__("0615")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("真正有了编辑单元格动作的时候执行，例如用户通过键盘输入内容，或者用鼠标单击了下拉按钮。")]
		[Category("A.编辑")]
		[o_oo_oOo__(2.0)]
		public EventString StartEdit
		{
			get
			{
				return this.oo._Oo.;
			}
			set
			{
				this.oo._Oo. = value;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002E86 RID: 11910 RVA: 0x0015110B File Offset: 0x0014F30B
		// (set) Token: 0x06002E87 RID: 11911 RVA: 0x00151113 File Offset: 0x0014F313
		[O0_O0O(true)]
		[Description("单元格真正进入编辑状态之前执行，此时编辑框(Editor)已经初始化，可以设置其属性。")]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Browsable(false)]
		[o_oo_oOo__(2.1)]
		public EventString SetupEditor
		{
			get
			{
				return this.Oo0.o0.;
			}
			set
			{
				this.Oo0.o0. = value;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x0015111C File Offset: 0x0014F31C
		// (set) Token: 0x06002E89 RID: 11913 RVA: 0x00151124 File Offset: 0x0014F324
		[o_00__("0617")]
		[Description("结束编辑单元格前执行，通常用于验证输入的内容。")]
		[Category("A.编辑")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		public EventString ValidateEdit
		{
			get
			{
				return this.o0_OOO._.;
			}
			set
			{
				this.o0_OOO._. = value;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002E8A RID: 11914 RVA: 0x0015112D File Offset: 0x0014F32D
		// (set) Token: 0x06002E8B RID: 11915 RVA: 0x00151135 File Offset: 0x0014F335
		[o_00__("0616")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("结束编辑单元格后执行，通常用于执行一些特定的操作和计算。")]
		[Category("A.编辑")]
		[o_oo_oOo__(4.0)]
		public EventString AfterEdit
		{
			get
			{
				return this.o_.o00OOoOO_.;
			}
			set
			{
				this.o_.o00OOoOO_. = value;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002E8C RID: 11916 RVA: 0x0015113E File Offset: 0x0014F33E
		// (set) Token: 0x06002E8D RID: 11917 RVA: 0x00151146 File Offset: 0x0014F346
		[o_00__("0619")]
		[Description("编辑框中内容发生变化时执行。")]
		[O0_O0O(true)]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.1)]
		public EventString ChangeEdit
		{
			get
			{
				return this.o__000OOOo.O.;
			}
			set
			{
				this.o__000OOOo.O. = value;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002E8E RID: 11918 RVA: 0x0015114F File Offset: 0x0014F34F
		// (set) Token: 0x06002E8F RID: 11919 RVA: 0x00151157 File Offset: 0x0014F357
		[o_00__("0620")]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在编辑框(Editor)输入一字符键时执行。")]
		[o_oo_oOo__(4.2)]
		[O0_O0O(true)]
		public EventString KeyPressEdit
		{
			get
			{
				return this.o_o.OO.;
			}
			set
			{
				this.o_o.OO. = value;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x00151160 File Offset: 0x0014F360
		// (set) Token: 0x06002E91 RID: 11921 RVA: 0x00151168 File Offset: 0x0014F368
		[o_00__("0622")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("A.编辑")]
		[Description("在编辑状态时，按下一按键时执行。")]
		[o_oo_oOo__(4.3)]
		[O0_O0O(true)]
		public EventString KeyDownEdit
		{
			get
			{
				return this.o000O.00__.;
			}
			set
			{
				this.o000O.00__. = value;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002E92 RID: 11922 RVA: 0x00151171 File Offset: 0x0014F371
		// (set) Token: 0x06002E93 RID: 11923 RVA: 0x00151179 File Offset: 0x0014F379
		[o_00__("0623")]
		[Category("A.编辑")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在编辑状态时，松开一按键时执行。")]
		[o_oo_oOo__(4.4)]
		public EventString KeyUpEdit
		{
			get
			{
				return this.Oo._O__.;
			}
			set
			{
				this.Oo._O__. = value;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002E94 RID: 11924 RVA: 0x00151182 File Offset: 0x0014F382
		// (set) Token: 0x06002E95 RID: 11925 RVA: 0x0015118A File Offset: 0x0014F38A
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单击单元格按钮后执行。")]
		[Category("A.编辑")]
		[o_00__("0642")]
		[o_oo_oOo__(4.5)]
		[O0_O0O(true)]
		public EventString CellButtonClick
		{
			get
			{
				return this.OOO0.Oo00oo.;
			}
			set
			{
				this.OOO0.Oo00oo. = value;
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002E96 RID: 11926 RVA: 0x00151193 File Offset: 0x0014F393
		// (set) Token: 0x06002E97 RID: 11927 RVA: 0x0015119B File Offset: 0x0014F39B
		[o_00__("0624")]
		[O0_O0O(true)]
		[DisplayName("DataColChanging")]
		[Description("某一列的内容变化前执行，通常用于验证该列内容。")]
		[Category("B.数据")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		public EventString DataColChanging
		{
			get
			{
				return this.O__O0._0oOO.;
			}
			set
			{
				this.O__O0._0oOO. = value;
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002E98 RID: 11928 RVA: 0x001511A4 File Offset: 0x0014F3A4
		// (set) Token: 0x06002E99 RID: 11929 RVA: 0x001511AC File Offset: 0x0014F3AC
		[DisplayName("DataColChanged")]
		[o_00__("0625")]
		[Description("某一列的内容变化后执行，通常用于执行一些特定的操作和计算。")]
		[Category("B.数据")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(6.0)]
		[O0_O0O(true)]
		public EventString DataColChanged
		{
			get
			{
				return this.o__O_0._0.;
			}
			set
			{
				this.o__O_0._0. = value;
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x001511B5 File Offset: 0x0014F3B5
		// (set) Token: 0x06002E9B RID: 11931 RVA: 0x001511BD File Offset: 0x0014F3BD
		[Description("保存某一行之前执行，通常用于对数据进行保存前的验证！。")]
		[o_00__("0628")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("B.数据")]
		[o_oo_oOo__(6.1)]
		public EventString BeforeSaveDataRow
		{
			get
			{
				return this.O_0O.0O0__o0oO.;
			}
			set
			{
				this.O_0O.0O0__o0oO. = value;
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06002E9C RID: 11932 RVA: 0x001511C6 File Offset: 0x0014F3C6
		// (set) Token: 0x06002E9D RID: 11933 RVA: 0x001511CE File Offset: 0x0014F3CE
		[o_00__("3755")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("保存某一行之后执行。")]
		[O0_O0O(true)]
		[Category("B.数据")]
		[o_oo_oOo__(6.11)]
		public EventString AfterSaveDataRow
		{
			get
			{
				return this.O___oo.ooo00.;
			}
			set
			{
				this.O___oo.ooo00. = value;
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002E9E RID: 11934 RVA: 0x001511D7 File Offset: 0x0014F3D7
		// (set) Token: 0x06002E9F RID: 11935 RVA: 0x001511DF File Offset: 0x0014F3DF
		[o_00__("0629")]
		[Description("增加行之前执行。")]
		[Category("C.增加行")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.1)]
		public EventString BeforeAddDataRow
		{
			get
			{
				return this.O_OO_.o.;
			}
			set
			{
				this.O_OO_.o. = value;
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x001511E8 File Offset: 0x0014F3E8
		// (set) Token: 0x06002EA1 RID: 11937 RVA: 0x001511F0 File Offset: 0x0014F3F0
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0630")]
		[Description("增加一行时执行，此时DataRow还处于孤立状态，并未真正增加到DataTable中。")]
		[O0_O0O(true)]
		[Category("C.增加行")]
		[o_oo_oOo__(9.0)]
		public EventString DataRowAdding
		{
			get
			{
				return this.o_o0.o_o__OO_.;
			}
			set
			{
				this.o_o0.o_o__OO_. = value;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x001511F9 File Offset: 0x0014F3F9
		// (set) Token: 0x06002EA3 RID: 11939 RVA: 0x00151201 File Offset: 0x0014F401
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("C.增加行")]
		[o_00__("0631")]
		[Description("增加一行后执行，此时DataRow已经真正增加到DataTable中。")]
		[o_oo_oOo__(10.0)]
		[O0_O0O(true)]
		public EventString DataRowAdded
		{
			get
			{
				return this.oO_0oo__.Oo_.;
			}
			set
			{
				this.oO_0oo__.Oo_. = value;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x0015120A File Offset: 0x0014F40A
		// (set) Token: 0x06002EA5 RID: 11941 RVA: 0x00151212 File Offset: 0x0014F412
		[Description("删除行之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0632")]
		[Category("D.删除行")]
		[o_oo_oOo__(10.1)]
		[O0_O0O(true)]
		public EventString BeforeDeleteDataRow
		{
			get
			{
				return this.o.__o0o0_.;
			}
			set
			{
				this.o.__o0o0_. = value;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x0015121B File Offset: 0x0014F41B
		// (set) Token: 0x06002EA7 RID: 11943 RVA: 0x00151223 File Offset: 0x0014F423
		[o_00__("0633")]
		[Category("D.删除行")]
		[Description("删除某一行时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(11.0)]
		[O0_O0O(true)]
		public EventString DataRowDeleting
		{
			get
			{
				return this.O0Oo.o__Ooo.;
			}
			set
			{
				this.O0Oo.o__Ooo. = value;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002EA8 RID: 11944 RVA: 0x0015122C File Offset: 0x0014F42C
		// (set) Token: 0x06002EA9 RID: 11945 RVA: 0x00151234 File Offset: 0x0014F434
		[Category("D.删除行")]
		[Description("删除某一行之后执行。")]
		[o_00__("0634")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(12.0)]
		[O0_O0O(true)]
		public EventString DataRowDeleted
		{
			get
			{
				return this.OoOO_.0.;
			}
			set
			{
				this.OoOO_.0. = value;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06002EAA RID: 11946 RVA: 0x0015123D File Offset: 0x0014F43D
		// (set) Token: 0x06002EAB RID: 11947 RVA: 0x00151245 File Offset: 0x0014F445
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0635")]
		[O0_O0O(true)]
		[Description("行的锁定状态发生变化之前执行。")]
		[Category("E.锁定行")]
		[o_oo_oOo__(13.0)]
		public EventString DataRowLockedChanging
		{
			get
			{
				return this.ooo__.O_.;
			}
			set
			{
				this.ooo__.O_. = value;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x0015124E File Offset: 0x0014F44E
		// (set) Token: 0x06002EAD RID: 11949 RVA: 0x00151256 File Offset: 0x0014F456
		[o_00__("0636")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("行的锁定状态发生变化之后执行。")]
		[Category("E.锁定行")]
		[o_oo_oOo__(14.0)]
		[O0_O0O(true)]
		public EventString DataRowLockedChanged
		{
			get
			{
				return this.o_O_O.Oo__oO0.;
			}
			set
			{
				this.o_O_O.Oo__oO0. = value;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x0015125F File Offset: 0x0014F45F
		// (set) Token: 0x06002EAF RID: 11951 RVA: 0x00151267 File Offset: 0x0014F467
		[Category("F.选择")]
		[Description("选择不同记录后执行，也就是Current属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0641")]
		[o_oo_oOo__(14.0)]
		public EventString CurrentChanged
		{
			get
			{
				return this.Oo_.Oo.;
			}
			set
			{
				this.Oo_.Oo. = value;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x00151270 File Offset: 0x0014F470
		// (set) Token: 0x06002EB1 RID: 11953 RVA: 0x00151278 File Offset: 0x0014F478
		[Description("选择不同行后执行，也就是Position属性发生变化后执行")]
		[o_00__("0640")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("F.选择")]
		[o_oo_oOo__(15.0)]
		public EventString PositionChanged
		{
			get
			{
				return this.oO0o_0.0o.;
			}
			set
			{
				this.oO0o_0.0o. = value;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x00151281 File Offset: 0x0014F481
		// (set) Token: 0x06002EB3 RID: 11955 RVA: 0x00151289 File Offset: 0x0014F489
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0644")]
		[Description("选择不同的单元格前执行，也就是表的RowSel、ColSel属性发生变化前执行。")]
		[Category("F.选择")]
		[o_oo_oOo__(16.0)]
		public EventString BeforeSelChange
		{
			get
			{
				return this.o0.o_O00O.;
			}
			set
			{
				this.o0.o_O00O. = value;
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x00151292 File Offset: 0x0014F492
		// (set) Token: 0x06002EB5 RID: 11957 RVA: 0x0015129A File Offset: 0x0014F49A
		[Category("F.选择")]
		[Description("选择不同的单元格后执行，也就是表的RowSel、ColSel属性发生变化后执行。")]
		[o_00__("0645")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(16.1)]
		[O0_O0O(true)]
		public EventString AfterSelChange
		{
			get
			{
				return this.Oo0O_Oo._.;
			}
			set
			{
				this.Oo0O_Oo._. = value;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x001512A3 File Offset: 0x0014F4A3
		// (set) Token: 0x06002EB7 RID: 11959 RVA: 0x001512AB File Offset: 0x0014F4AB
		[Description("选择不同的区域前执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化前执行。")]
		[o_00__("0646")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
		[o_oo_oOo__(17.0)]
		[O0_O0O(true)]
		public EventString BeforeSelRangeChange
		{
			get
			{
				return this.ooOO.O_0oOo.;
			}
			set
			{
				this.ooOO.O_0oOo. = value;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002EB8 RID: 11960 RVA: 0x001512B4 File Offset: 0x0014F4B4
		// (set) Token: 0x06002EB9 RID: 11961 RVA: 0x001512BC File Offset: 0x0014F4BC
		[Description("选择不同的区域后执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化后执行。")]
		[o_00__("0647")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
		[o_oo_oOo__(17.1)]
		[O0_O0O(true)]
		public EventString AfterSelRangeChange
		{
			get
			{
				return this.O.0o00OO_OO.;
			}
			set
			{
				this.O.0o00OO_OO. = value;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x001512C5 File Offset: 0x0014F4C5
		// (set) Token: 0x06002EBB RID: 11963 RVA: 0x001512CD File Offset: 0x0014F4CD
		[Category("G.复选")]
		[Description("修改行复选框状态前执行。")]
		[o_00__("1639")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(19.0)]
		[O0_O0O(true)]
		public EventString BeforeCheckRow
		{
			get
			{
				return this.Oo.0oO0_.;
			}
			set
			{
				this.Oo.0oO0_. = value;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x001512D6 File Offset: 0x0014F4D6
		// (set) Token: 0x06002EBD RID: 11965 RVA: 0x001512DE File Offset: 0x0014F4DE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1640")]
		[Description("修改行复选框状态后执行。")]
		[O0_O0O(true)]
		[Category("G.复选")]
		[o_oo_oOo__(19.1)]
		public EventString AfterCheckRow
		{
			get
			{
				return this.O_OO__oO0.0o.;
			}
			set
			{
				this.O_OO__oO0.0o. = value;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002EBE RID: 11966 RVA: 0x001512E7 File Offset: 0x0014F4E7
		// (set) Token: 0x06002EBF RID: 11967 RVA: 0x001512EF File Offset: 0x0014F4EF
		[Description("移动行后执行。")]
		[o_00__("1847")]
		[Category("H.调整")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(18.0)]
		[O0_O0O(true)]
		public EventString AfterMoveRow
		{
			get
			{
				return this.O.00oO.;
			}
			set
			{
				this.O.00oO. = value;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002EC0 RID: 11968 RVA: 0x001512F8 File Offset: 0x0014F4F8
		// (set) Token: 0x06002EC1 RID: 11969 RVA: 0x00151300 File Offset: 0x0014F500
		[o_00__("2271")]
		[Description("移动行前执行。")]
		[Category("H.调整")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(17.9)]
		[O0_O0O(true)]
		public EventString BeforeMoveRow
		{
			get
			{
				return this.o000._0O00o__0.;
			}
			set
			{
				this.o000._0O00o__0. = value;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x00151309 File Offset: 0x0014F509
		// (set) Token: 0x06002EC3 RID: 11971 RVA: 0x00151311 File Offset: 0x0014F511
		[O0_O0O(true)]
		[Category("H.调整")]
		[Description("拖动列之前发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0648")]
		[o_oo_oOo__(19.0)]
		public EventString BeforeDragColumn
		{
			get
			{
				return this.o.0oOoo_.;
			}
			set
			{
				this.o.0oOoo_. = value;
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002EC4 RID: 11972 RVA: 0x0015131A File Offset: 0x0014F51A
		// (set) Token: 0x06002EC5 RID: 11973 RVA: 0x00151322 File Offset: 0x0014F522
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("拖动列之后发生。")]
		[O0_O0O(true)]
		[Category("H.调整")]
		[o_00__("0649")]
		[o_oo_oOo__(20.0)]
		public EventString AfterDragColumn
		{
			get
			{
				return this.OO_Oo0o.__O.;
			}
			set
			{
				this.OO_Oo0o.__O. = value;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x0015132B File Offset: 0x0014F52B
		// (set) Token: 0x06002EC7 RID: 11975 RVA: 0x00151333 File Offset: 0x0014F533
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0650")]
		[Description("调整冻结区之前发生。")]
		[O0_O0O(true)]
		[Category("H.调整")]
		[o_oo_oOo__(21.0)]
		public EventString BeforeFreezeColumn
		{
			get
			{
				return this.OoooOO.0.;
			}
			set
			{
				this.OoooOO.0. = value;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x0015133C File Offset: 0x0014F53C
		// (set) Token: 0x06002EC9 RID: 11977 RVA: 0x00151344 File Offset: 0x0014F544
		[o_00__("0651")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("调整冻结区之后发生。")]
		[O0_O0O(true)]
		[Category("H.调整")]
		[o_oo_oOo__(22.0)]
		public EventString AfterFreezeColumn
		{
			get
			{
				return this.o.O__.;
			}
			set
			{
				this.o.O__. = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x0015134D File Offset: 0x0014F54D
		// (set) Token: 0x06002ECB RID: 11979 RVA: 0x00151355 File Offset: 0x0014F555
		[o_00__("0652")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("调整列宽之前发生。")]
		[Category("H.调整")]
		[o_oo_oOo__(23.0)]
		public EventString BeforeResizeColumn
		{
			get
			{
				return this.oO_.o0oOooO__o.;
			}
			set
			{
				this.oO_.o0oOooO__o. = value;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x0015135E File Offset: 0x0014F55E
		// (set) Token: 0x06002ECD RID: 11981 RVA: 0x00151366 File Offset: 0x0014F566
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0653")]
		[O0_O0O(true)]
		[Description("调整列宽之后发生。")]
		[Category("H.调整")]
		[o_oo_oOo__(24.0)]
		public EventString AfterResizeColumn
		{
			get
			{
				return this.o_0O.oO.;
			}
			set
			{
				this.o_0O.oO. = value;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x0015136F File Offset: 0x0014F56F
		// (set) Token: 0x06002ECF RID: 11983 RVA: 0x00151377 File Offset: 0x0014F577
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0654")]
		[O0_O0O(true)]
		[Description("调整行高之前发生。")]
		[Category("H.调整")]
		[o_oo_oOo__(25.0)]
		public EventString BeforeResizeRow
		{
			get
			{
				return this.oo00.O_O0O.;
			}
			set
			{
				this.oo00.O_O0O. = value;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x00151380 File Offset: 0x0014F580
		// (set) Token: 0x06002ED1 RID: 11985 RVA: 0x00151388 File Offset: 0x0014F588
		[Description("调整行高之后发生。")]
		[o_00__("0655")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("H.调整")]
		[o_oo_oOo__(26.0)]
		public EventString AfterResizeRow
		{
			get
			{
				return this.oO_.O.;
			}
			set
			{
				this.oO_.O. = value;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x00151391 File Offset: 0x0014F591
		// (set) Token: 0x06002ED3 RID: 11987 RVA: 0x00151399 File Offset: 0x0014F599
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0656")]
		[Description("绘制某一单元格的时候执行，该事件执行非常频繁，对性能影响极大，代码必需简洁高效,不能有耗时的计算和操作。")]
		[Category("I.绘制")]
		[o_oo_oOo__(28.0)]
		public EventString DrawCell
		{
			get
			{
				return this.OO.__00.;
			}
			set
			{
				this.OO.__00. = value;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x001513A2 File Offset: 0x0014F5A2
		// (set) Token: 0x06002ED5 RID: 11989 RVA: 0x001513AA File Offset: 0x0014F5AA
		[Description("绘制某一行之前执行，通常用于动态设置行高。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1952")]
		[Category("I.绘制")]
		[o_oo_oOo__(28.1)]
		[O0_O0O(true)]
		public EventString BeforeDrawRow
		{
			get
			{
				return this.o_OO00_o.o_o.;
			}
			set
			{
				this.o_OO00_o.o_o. = value;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x001513B3 File Offset: 0x0014F5B3
		// (set) Token: 0x06002ED7 RID: 11991 RVA: 0x001513BB File Offset: 0x0014F5BB
		[Description("重新加载数据之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2057")]
		[Category("J.加载")]
		[o_oo_oOo__(29.0)]
		[O0_O0O(true)]
		public EventString BeforeLoad
		{
			get
			{
				return this.O.0o0o.;
			}
			set
			{
				this.O.0o0o. = value;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x001513C4 File Offset: 0x0014F5C4
		// (set) Token: 0x06002ED9 RID: 11993 RVA: 0x001513CC File Offset: 0x0014F5CC
		[Description("重新加载数据之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2058")]
		[Category("J.加载")]
		[o_oo_oOo__(30.0)]
		[O0_O0O(true)]
		public EventString AfterLoad
		{
			get
			{
				return this.O000.OoOO0_00o.;
			}
			set
			{
				this.O000.OoOO0_00o. = value;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06002EDA RID: 11994 RVA: 0x001513D5 File Offset: 0x0014F5D5
		// (set) Token: 0x06002EDB RID: 11995 RVA: 0x001513DD File Offset: 0x0014F5DD
		[Description("筛选数据之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2059")]
		[Category("K.筛选")]
		[o_oo_oOo__(31.0)]
		[O0_O0O(true)]
		public EventString BeforeFilter
		{
			get
			{
				return this.O0O.0.;
			}
			set
			{
				this.O0O.0. = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x001513E6 File Offset: 0x0014F5E6
		// (set) Token: 0x06002EDD RID: 11997 RVA: 0x001513EE File Offset: 0x0014F5EE
		[Description("筛选数据之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2060")]
		[Category("K.筛选")]
		[o_oo_oOo__(32.0)]
		[O0_O0O(true)]
		public EventString AfterFilter
		{
			get
			{
				return this.o0_OO_.oo.;
			}
			set
			{
				this.o0_OO_.oo. = value;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x001513F7 File Offset: 0x0014F5F7
		// (set) Token: 0x06002EDF RID: 11999 RVA: 0x001513FF File Offset: 0x0014F5FF
		[Description("数据排序之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2061")]
		[Category("L.排序")]
		[o_oo_oOo__(33.0)]
		[O0_O0O(true)]
		public EventString BeforeSort
		{
			get
			{
				return this.O0.O.;
			}
			set
			{
				this.O0.O. = value;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x00151408 File Offset: 0x0014F608
		// (set) Token: 0x06002EE1 RID: 12001 RVA: 0x00151410 File Offset: 0x0014F610
		[Description("数据排序之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2062")]
		[Category("L.排序")]
		[o_oo_oOo__(34.0)]
		[O0_O0O(true)]
		public EventString AfterSort
		{
			get
			{
				return this.o0oo0O._O0.;
			}
			set
			{
				this.o0oo0O._O0. = value;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x00151419 File Offset: 0x0014F619
		// (set) Token: 0x06002EE3 RID: 12003 RVA: 0x00151421 File Offset: 0x0014F621
		[Description("双击单元格后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1499")]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.0)]
		[O0_O0O(true)]
		public EventString DoubleClick
		{
			get
			{
				return this.oo.O00.;
			}
			set
			{
				this.oo.O00. = value;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x0015142A File Offset: 0x0014F62A
		// (set) Token: 0x06002EE5 RID: 12005 RVA: 0x00151432 File Offset: 0x0014F632
		[Description("单击单元格后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2386")]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.0)]
		[O0_O0O(true)]
		public EventString Click
		{
			get
			{
				return this.o_OOO.O_.;
			}
			set
			{
				this.o_OOO.O_. = value;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x0015143B File Offset: 0x0014F63B
		// (set) Token: 0x06002EE7 RID: 12007 RVA: 0x00151443 File Offset: 0x0014F643
		[Description("鼠标进入某个单元格的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2678")]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.5)]
		[O0_O0O(true)]
		public EventString MouseEnterCell
		{
			get
			{
				return this.O0oOoOO0.oo.;
			}
			set
			{
				this.O0oOoOO0.oo. = value;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x0015144C File Offset: 0x0014F64C
		// (set) Token: 0x06002EE9 RID: 12009 RVA: 0x00151454 File Offset: 0x0014F654
		[Description("鼠标离开某个单元格的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2679")]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.5)]
		[O0_O0O(true)]
		public EventString MouseLeaveCell
		{
			get
			{
				return this.o0Oo_.O_oo000_.;
			}
			set
			{
				this.o0Oo_.O_oo000_. = value;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06002EEA RID: 12010 RVA: 0x0015145D File Offset: 0x0014F65D
		// (set) Token: 0x06002EEB RID: 12011 RVA: 0x00151465 File Offset: 0x0014F665
		[Description("鼠标停留在某个单元格的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3750")]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.55)]
		[O0_O0O(true)]
		public EventString MouseHoverCell
		{
			get
			{
				return this.O__0o.O00OoO0_.;
			}
			set
			{
				this.O__0o.O00OoO0_. = value;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002EEC RID: 12012 RVA: 0x0015146E File Offset: 0x0014F66E
		// (set) Token: 0x06002EED RID: 12013 RVA: 0x00151476 File Offset: 0x0014F676
		[Description("双击行头时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2929")]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.6)]
		[O0_O0O(true)]
		public EventString DoubleClickRowHeader
		{
			get
			{
				return this.Oo_.Oo_.;
			}
			set
			{
				this.Oo_.Oo_. = value;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002EEE RID: 12014 RVA: 0x0015147F File Offset: 0x0014F67F
		// (set) Token: 0x06002EEF RID: 12015 RVA: 0x00151487 File Offset: 0x0014F687
		[Description("压下按键时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1642")]
		[Category("M.鼠标与键盘")]
		[O0_O0O(true)]
		[o_oo_oOo__(38.0)]
		public EventString KeyDown
		{
			get
			{
				return this.O0.OOooo0OO.;
			}
			set
			{
				this.O0.OOooo0OO. = value;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x00151490 File Offset: 0x0014F690
		// (set) Token: 0x06002EF1 RID: 12017 RVA: 0x00151498 File Offset: 0x0014F698
		[Description("松开按键执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1643")]
		[Category("M.鼠标与键盘")]
		[O0_O0O(true)]
		[o_oo_oOo__(39.0)]
		public EventString KeyUp
		{
			get
			{
				return this.O._O0_.;
			}
			set
			{
				this.O._O0_. = value;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002EF2 RID: 12018 RVA: 0x001514A1 File Offset: 0x0014F6A1
		// (set) Token: 0x06002EF3 RID: 12019 RVA: 0x001514A9 File Offset: 0x0014F6A9
		[Description("向图片列或文件列添加文件的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2210")]
		[Category("N.附件")]
		[o_oo_oOo__(35.1)]
		[O0_O0O(true)]
		public EventString BeforeAttachFile
		{
			get
			{
				return this.o__oo._O.;
			}
			set
			{
				this.o__oo._O. = value;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002EF4 RID: 12020 RVA: 0x001514B2 File Offset: 0x0014F6B2
		// (set) Token: 0x06002EF5 RID: 12021 RVA: 0x001514BA File Offset: 0x0014F6BA
		[Category("N.附件")]
		[o_00__("2637")]
		[Description("打开附件文件或者图片的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(35.2)]
		[O0_O0O(true)]
		public EventString BeforeOpenFile
		{
			get
			{
				return this.o.00_00_o0.;
			}
			set
			{
				this.o.00_00_o0. = value;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002EF6 RID: 12022 RVA: 0x001514C3 File Offset: 0x0014F6C3
		// (set) Token: 0x06002EF7 RID: 12023 RVA: 0x001514CB File Offset: 0x0014F6CB
		[o_00__("2638")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("添加附件文件或者图片的时候执行")]
		[O0_O0O(true)]
		[Category("N.附件")]
		[o_oo_oOo__(35.0)]
		public EventString BeforeAddFile
		{
			get
			{
				return this.OO0oO_.O.;
			}
			set
			{
				this.OO0oO_.O. = value;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06002EF8 RID: 12024 RVA: 0x001514D4 File Offset: 0x0014F6D4
		// (set) Token: 0x06002EF9 RID: 12025 RVA: 0x001514DC File Offset: 0x0014F6DC
		[o_00__("2716")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("删除附件文件或图片的时候执行")]
		[Category("N.附件")]
		[o_oo_oOo__(35.3)]
		public EventString BeforeDeleteFile
		{
			get
			{
				return this.o0OoO_0.o0oO00.;
			}
			set
			{
				this.o0OoO_0.o0oO00. = value;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06002EFA RID: 12026 RVA: 0x001514E5 File Offset: 0x0014F6E5
		// (set) Token: 0x06002EFB RID: 12027 RVA: 0x001514ED File Offset: 0x0014F6ED
		[o_00__("0661")]
		[Category("O.杂项")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("加载表设置后执行，可以在此处添加代码，对表和列的属性进行设置。")]
		[o_oo_oOo__(35.0)]
		public EventString AfterLoadTableSetting
		{
			get
			{
				return this.oo.00.;
			}
			set
			{
				this.oo.00. = value;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06002EFC RID: 12028 RVA: 0x001514F6 File Offset: 0x0014F6F6
		// (set) Token: 0x06002EFD RID: 12029 RVA: 0x001514FE File Offset: 0x0014F6FE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("O.杂项")]
		[o_00__("0662")]
		[Description("显示快捷菜单之前执行，可以在此禁止显示快捷菜单，或更改要显示的快捷菜单。")]
		[O0_O0O(true)]
		[o_oo_oOo__(36.0)]
		public EventString BeforeShowContextMenu
		{
			get
			{
				return this.ooo0O_o.o.;
			}
			set
			{
				this.ooo0O_o.o. = value;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002EFE RID: 12030 RVA: 0x00151507 File Offset: 0x0014F707
		// (set) Token: 0x06002EFF RID: 12031 RVA: 0x0015150F File Offset: 0x0014F70F
		[Category("O.杂项")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2357")]
		[o_oo_oOo__(40.0)]
		[Description("滚动表格后执行")]
		[O0_O0O(true)]
		public EventString AfterScroll
		{
			get
			{
				return this.Oo.__o0___.;
			}
			set
			{
				this.Oo.__o0___. = value;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002F00 RID: 12032 RVA: 0x00151518 File Offset: 0x0014F718
		// (set) Token: 0x06002F01 RID: 12033 RVA: 0x00151525 File Offset: 0x0014F725
		[Category("鼠标")]
		[o_oo_oOo__(2.0)]
		[Description("是否可以利用鼠标拖动列标题来调整列位置。")]
		[DisplayName("允许拖动列")]
		[DefaultValue(true)]
		public bool AllowDragColumn
		{
			get
			{
				return this.o.Oo..AllowDragColumn;
			}
			set
			{
				this.o.Oo..AllowDragColumn = value;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x00151533 File Offset: 0x0014F733
		// (set) Token: 0x06002F03 RID: 12035 RVA: 0x00151540 File Offset: 0x0014F740
		[o_oo_oOo__(3.0)]
		[DefaultValue(true)]
		[DisplayName("允许冻结列")]
		[Description("是否可以利用鼠标拖动来调整冻结列数。")]
		[Category("鼠标")]
		public bool AllowFreezeColumn
		{
			get
			{
				return this.o.Oo..AllowFreezeColumn;
			}
			set
			{
				this.o.Oo..AllowFreezeColumn = value;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x0015154E File Offset: 0x0014F74E
		// (set) Token: 0x06002F05 RID: 12037 RVA: 0x0015155B File Offset: 0x0014F75B
		[Category("鼠标")]
		[o_oo_oOo__(4.0)]
		[Description("是否可以利用鼠标拖动来调整列宽。")]
		[DefaultValue(true)]
		[DisplayName("允许调整列宽")]
		public bool AllowResizeColumn
		{
			get
			{
				return this.o.Oo..AllowResizeColumn;
			}
			set
			{
				this.o.Oo..AllowResizeColumn = value;
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x00151569 File Offset: 0x0014F769
		// (set) Token: 0x06002F07 RID: 12039 RVA: 0x00151576 File Offset: 0x0014F776
		[DefaultValue(true)]
		[o_oo_oOo__(5.0)]
		[Category("鼠标")]
		[DisplayName("允许调整行高")]
		[Description("是否可以利用鼠标拖动来调整行高。")]
		public bool AllowResizeRow
		{
			get
			{
				return this.o.Oo..AllowResizeRow;
			}
			set
			{
				this.o.Oo..AllowResizeRow = value;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x00151584 File Offset: 0x0014F784
		// (set) Token: 0x06002F09 RID: 12041 RVA: 0x00151591 File Offset: 0x0014F791
		[Category("鼠标")]
		[DisplayName("允许分别调整行高")]
		[Description("用鼠标调整行高时，是否可以分别调整没每一行的高度。")]
		[DefaultValue(false)]
		[o_oo_oOo__(6.0)]
		public bool AllowResizeSingleRow
		{
			get
			{
				return this.o.Oo..AllowResizeSingleRow;
			}
			set
			{
				this.o.Oo..AllowResizeSingleRow = value;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002F0A RID: 12042 RVA: 0x0015159F File Offset: 0x0014F79F
		// (set) Token: 0x06002F0B RID: 12043 RVA: 0x001515AC File Offset: 0x0014F7AC
		[DisplayName("允许编辑")]
		[Category("操作")]
		[o_oo_oOo__(-1.0)]
		[DefaultValue(true)]
		public bool AllowEdit
		{
			get
			{
				return this.o.Oo..AllowEdit;
			}
			set
			{
				this.o.Oo..AllowEdit = value;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06002F0C RID: 12044 RVA: 0x001515BA File Offset: 0x0014F7BA
		// (set) Token: 0x06002F0D RID: 12045 RVA: 0x001515C7 File Offset: 0x0014F7C7
		[Category("操作")]
		[DefaultValue(0)]
		[DisplayName("保持编辑状态")]
		[o_oo_oOo__(-0.9)]
		public BooleanEnum PreserveEditMode
		{
			get
			{
				return this.o.Oo..PreserveEditMode2;
			}
			set
			{
				this.o.Oo..PreserveEditMode2 = value;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x001515D5 File Offset: 0x0014F7D5
		// (set) Token: 0x06002F0F RID: 12047 RVA: 0x001515E2 File Offset: 0x0014F7E2
		[DisplayName("允许增加行")]
		[DefaultValue(true)]
		[o_oo_oOo__(7.0)]
		[Category("操作")]
		public bool AllowAddNew
		{
			get
			{
				return this.o.Oo..AllowAddNew;
			}
			set
			{
				this.o.Oo..AllowAddNew = value;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06002F10 RID: 12048 RVA: 0x001515F0 File Offset: 0x0014F7F0
		// (set) Token: 0x06002F11 RID: 12049 RVA: 0x001515FD File Offset: 0x0014F7FD
		[Category("操作")]
		[DefaultValue(false)]
		[o_oo_oOo__(7.1)]
		[DisplayName("自动增加行")]
		[Description("在最后一个单元格按回车时，是否自动增加一行")]
		public bool AutoAddNew
		{
			get
			{
				return this.o.Oo..AutoAddNew;
			}
			set
			{
				this.o.Oo..AutoAddNew = value;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x0015160B File Offset: 0x0014F80B
		// (set) Token: 0x06002F13 RID: 12051 RVA: 0x00151618 File Offset: 0x0014F818
		[Category("操作")]
		[DisplayName("允许删除行")]
		[o_oo_oOo__(8.0)]
		[DefaultValue(true)]
		public bool AllowDelete
		{
			get
			{
				return this.o.Oo..AllowDelete;
			}
			set
			{
				this.o.Oo..AllowDelete = value;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x00151626 File Offset: 0x0014F826
		// (set) Token: 0x06002F15 RID: 12053 RVA: 0x00151633 File Offset: 0x0014F833
		[DisplayName("允许锁定行")]
		[DefaultValue(true)]
		[o_oo_oOo__(9.0)]
		[Category("操作")]
		public bool AllowLockRow
		{
			get
			{
				return this.o.Oo..AllowLockRow;
			}
			set
			{
				this.o.Oo..AllowLockRow = value;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x00151641 File Offset: 0x0014F841
		// (set) Token: 0x06002F17 RID: 12055 RVA: 0x0015164E File Offset: 0x0014F84E
		[DefaultValue(true)]
		[o_oo_oOo__(10.0)]
		[Category("操作")]
		[DisplayName("允许解锁行")]
		public bool AllowUnLockRow
		{
			get
			{
				return this.o.Oo..AllowUnlockRow;
			}
			set
			{
				this.o.Oo..AllowUnlockRow = value;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x0015165C File Offset: 0x0014F85C
		// (set) Token: 0x06002F19 RID: 12057 RVA: 0x00151669 File Offset: 0x0014F869
		[DefaultValue(true)]
		[Description("设为False，将禁止用户复制粘贴表中数据，防止重要数据被非法复制。")]
		[Category("操作")]
		[o_oo_oOo__(10.1)]
		[DisplayName("允许复制粘贴")]
		public bool AllowClipBoard
		{
			get
			{
				return this.o.Oo..AllowClipBoard;
			}
			set
			{
				this.o.Oo..AllowClipBoard = value;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x00151677 File Offset: 0x0014F877
		// (set) Token: 0x06002F1B RID: 12059 RVA: 0x00151684 File Offset: 0x0014F884
		[DisplayName("允许初始化")]
		[Description("设为False，将禁止用户初始化此表。")]
		[DefaultValue(true)]
		[Category("操作")]
		[o_oo_oOo__(10.2)]
		public bool AllowInitialize
		{
			get
			{
				return this.o.Oo..AllowInitialize;
			}
			set
			{
				this.o.Oo..AllowInitialize = value;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06002F1C RID: 12060 RVA: 0x00151692 File Offset: 0x0014F892
		// (set) Token: 0x06002F1D RID: 12061 RVA: 0x0015169F File Offset: 0x0014F89F
		[Category("操作")]
		[DefaultValue(true)]
		[o_oo_oOo__(10.2)]
		[DisplayName("允许重定向")]
		[Description("设为False，将禁止用户重定向此表。")]
		public bool AllowRedirect
		{
			get
			{
				return this.o.Oo..AllowRedirect;
			}
			set
			{
				this.o.Oo..AllowRedirect = value;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x001516AD File Offset: 0x0014F8AD
		// (set) Token: 0x06002F1F RID: 12063 RVA: 0x001516BA File Offset: 0x0014F8BA
		[Description("是否允许用户直接通过菜单筛选后台数据。")]
		[o_oo_oOo__(15.0)]
		[Category("操作")]
		[DefaultValue(false)]
		[DisplayName("分页后台筛选")]
		public bool AllowBackEndFilter
		{
			get
			{
				return this.o.Oo..OOooOo.o.;
			}
			set
			{
				this.o.Oo..AllowBackEndFilter = value;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x001516C8 File Offset: 0x0014F8C8
		// (set) Token: 0x06002F21 RID: 12065 RVA: 0x001516D5 File Offset: 0x0014F8D5
		[Category("操作")]
		[DefaultValue(true)]
		[Description("是否在删除行之前提示用户确认。")]
		[o_oo_oOo__(12.0)]
		[DisplayName("删除行需要确认")]
		public bool DeleteRowPrompt
		{
			get
			{
				return this.o.Oo..DeleteRowPrompt;
			}
			set
			{
				this.o.Oo..DeleteRowPrompt = value;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002F22 RID: 12066 RVA: 0x001516E3 File Offset: 0x0014F8E3
		// (set) Token: 0x06002F23 RID: 12067 RVA: 0x001516F0 File Offset: 0x0014F8F0
		[Category("操作")]
		[DefaultValue(false)]
		[o_oo_oOo__(13.0)]
		[DisplayName("按回车键向下移动")]
		public bool EnterKeyActionDown
		{
			get
			{
				return this.o.Oo..EnterKeyActionDown;
			}
			set
			{
				this.o.Oo..EnterKeyActionDown = value;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x001516FE File Offset: 0x0014F8FE
		// (set) Token: 0x06002F25 RID: 12069 RVA: 0x0015170B File Offset: 0x0014F90B
		[o_oo_oOo__(14.0)]
		[Category("操作")]
		[DisplayName("按Tab键向下移动")]
		[DefaultValue(false)]
		public bool TabKeyActionDown
		{
			get
			{
				return this.o.Oo..TabKeyActionDown;
			}
			set
			{
				this.o.Oo..TabKeyActionDown = value;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06002F26 RID: 12070 RVA: 0x0015171C File Offset: 0x0014F91C
		// (set) Token: 0x06002F27 RID: 12071 RVA: 0x0015172A File Offset: 0x0014F92A
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public bool SystemVisualStyle
		{
			get
			{
				bool result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06002F28 RID: 12072 RVA: 0x0015172C File Offset: 0x0014F92C
		// (set) Token: 0x06002F29 RID: 12073 RVA: 0x00151739 File Offset: 0x0014F939
		[Category("杂项")]
		[o_oo_oOo__(-1.0)]
		[DisplayName("表格样式")]
		[DefaultValue("(default)")]
		[Browsable(false)]
		public string Theme
		{
			get
			{
				return this.o.Oo..O0._oO_0O.;
			}
			set
			{
				this.o.Oo..O0._oO_0O. = value;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06002F2A RID: 12074 RVA: 0x00151747 File Offset: 0x0014F947
		// (set) Token: 0x06002F2B RID: 12075 RVA: 0x00151754 File Offset: 0x0014F954
		[Category("杂项")]
		[DisplayName("启用多层表头")]
		[DefaultValue(true)]
		[o_oo_oOo__(1.0)]
		public bool MultiRowHeader
		{
			get
			{
				return this.o.Oo..MultiRowHeader;
			}
			set
			{
				this.o.Oo..MultiRowHeader = value;
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06002F2C RID: 12076 RVA: 0x00151762 File Offset: 0x0014F962
		// (set) Token: 0x06002F2D RID: 12077 RVA: 0x0015176F File Offset: 0x0014F96F
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("杂项")]
		[DisplayName("自定义图标")]
		[o_oo_oOo__(2.0)]
		public string CustomImage
		{
			get
			{
				return this.o.Oo..frd_CustomImage;
			}
			set
			{
				this.o.Oo..frd_CustomImage = value;
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06002F2E RID: 12078 RVA: 0x0015177D File Offset: 0x0014F97D
		// (set) Token: 0x06002F2F RID: 12079 RVA: 0x0015178A File Offset: 0x0014F98A
		[TypeConverter(typeof(Oo0O0O0O))]
		[o_oo_oOo__(5.0)]
		[Category("杂项")]
		[DisplayName("责任设计者")]
		[Description("指定负责此表属性和事件设计的用户")]
		public string Developer
		{
			get
			{
				return this.o.Oo..Developer;
			}
			set
			{
				this.o.Oo..Developer = value;
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x00151798 File Offset: 0x0014F998
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public static bool Connected
		{
			get
			{
				return DataTableProperty.o_0._o___O_O.;
			}
		}

		// Token: 0x0400128C RID: 4748
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x0400128D RID: 4749
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400128E RID: 4750
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400128F RID: 4751
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001290 RID: 4752
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001291 RID: 4753
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001292 RID: 4754
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001293 RID: 4755
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001294 RID: 4756
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001295 RID: 4757
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001296 RID: 4758
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001297 RID: 4759
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001298 RID: 4760
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001299 RID: 4761
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400129A RID: 4762
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400129B RID: 4763
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400129C RID: 4764
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400129D RID: 4765
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400129E RID: 4766
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400129F RID: 4767
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A0 RID: 4768
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A1 RID: 4769
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A2 RID: 4770
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A3 RID: 4771
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A4 RID: 4772
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A5 RID: 4773
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A6 RID: 4774
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A7 RID: 4775
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A8 RID: 4776
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012A9 RID: 4777
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012AA RID: 4778
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012AB RID: 4779
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012AC RID: 4780
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012AD RID: 4781
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012AE RID: 4782
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012AF RID: 4783
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B0 RID: 4784
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B1 RID: 4785
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B2 RID: 4786
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B3 RID: 4787
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B4 RID: 4788
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B5 RID: 4789
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B6 RID: 4790
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B7 RID: 4791
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B8 RID: 4792
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012B9 RID: 4793
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012BA RID: 4794
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012BB RID: 4795
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012BC RID: 4796
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012BD RID: 4797
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012BE RID: 4798
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012BF RID: 4799
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C0 RID: 4800
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C1 RID: 4801
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C2 RID: 4802
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C3 RID: 4803
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C4 RID: 4804
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C5 RID: 4805
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C6 RID: 4806
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C7 RID: 4807
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C8 RID: 4808
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012C9 RID: 4809
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012CA RID: 4810
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012CB RID: 4811
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012CC RID: 4812
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012CD RID: 4813
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040012CE RID: 4814
		private int <<EMPTY_NAME>>;

		// Token: 0x040012CF RID: 4815
		private int <<EMPTY_NAME>>;

		// Token: 0x040012D0 RID: 4816
		private string <<EMPTY_NAME>>;

		// Token: 0x040012D1 RID: 4817
		private static bool <<EMPTY_NAME>> = true;
	}
}
