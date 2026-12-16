using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000326 RID: 806
	[O000o00("Table")]
	internal class DataTableProperty
	{
		// Token: 0x06002C5C RID: 11356 RVA: 0x00131B4C File Offset: 0x0012FD4C
		public DataTableProperty(DataTable A_0)
		{
			this.o.Oo. = A_0;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x00131B5B File Offset: 0x0012FD5B
		public DataTableProperty()
		{
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x00131B64 File Offset: 0x0012FD64
		static DataTableProperty()
		{
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find("DataFiles");
			if (dataRow == null)
			{
				DataTableProperty.o_0._o___O_O. = false;
				return;
			}
			if (Operators.CompareString(dataRow["Config"].ToString(), o__Oo__OOO0_.CRCCheckFile(Application.ExecutablePath), true) == 0)
			{
				DataTableProperty.o_0._o___O_O. = true;
				return;
			}
			DataTableProperty.o_0._o___O_O. = false;
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x00131BC5 File Offset: 0x0012FDC5
		// (set) Token: 0x06002C60 RID: 11360 RVA: 0x00131BD2 File Offset: 0x0012FDD2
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

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002C61 RID: 11361 RVA: 0x00131BE0 File Offset: 0x0012FDE0
		// (set) Token: 0x06002C62 RID: 11362 RVA: 0x00131BED File Offset: 0x0012FDED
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

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x00131BFB File Offset: 0x0012FDFB
		// (set) Token: 0x06002C64 RID: 11364 RVA: 0x00131C03 File Offset: 0x0012FE03
		[Description("进入单元格，准备编辑的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0605")]
		[Category("A.编辑")]
		[o_oo_oOo__(1.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x00131C0C File Offset: 0x0012FE0C
		// (set) Token: 0x06002C66 RID: 11366 RVA: 0x00131C14 File Offset: 0x0012FE14
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("真正有了编辑单元格动作的时候执行，例如用户通过键盘输入内容，或者用鼠标单击了下拉按钮。")]
		[o_00__("0615")]
		[Category("A.编辑")]
		[o_oo_oOo__(2.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002C67 RID: 11367 RVA: 0x00131C1D File Offset: 0x0012FE1D
		// (set) Token: 0x06002C68 RID: 11368 RVA: 0x00131C25 File Offset: 0x0012FE25
		[O0_O0O(true)]
		[Browsable(false)]
		[Description("单元格真正进入编辑状态之前执行，此时编辑框(Editor)已经初始化，可以设置其属性。")]
		[o_oo_oOo__(2.1)]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x00131C2E File Offset: 0x0012FE2E
		// (set) Token: 0x06002C6A RID: 11370 RVA: 0x00131C36 File Offset: 0x0012FE36
		[Category("A.编辑")]
		[Description("结束编辑单元格前执行，通常用于验证输入的内容。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0617")]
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

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06002C6B RID: 11371 RVA: 0x00131C3F File Offset: 0x0012FE3F
		// (set) Token: 0x06002C6C RID: 11372 RVA: 0x00131C47 File Offset: 0x0012FE47
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("结束编辑单元格后执行，通常用于执行一些特定的操作和计算。")]
		[o_00__("0616")]
		[o_oo_oOo__(4.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06002C6D RID: 11373 RVA: 0x00131C50 File Offset: 0x0012FE50
		// (set) Token: 0x06002C6E RID: 11374 RVA: 0x00131C58 File Offset: 0x0012FE58
		[Category("A.编辑")]
		[o_00__("0619")]
		[Description("编辑框中内容发生变化时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.1)]
		[O0_O0O(true)]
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

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x00131C61 File Offset: 0x0012FE61
		// (set) Token: 0x06002C70 RID: 11376 RVA: 0x00131C69 File Offset: 0x0012FE69
		[o_00__("0620")]
		[Description("在编辑框(Editor)输入一字符键时执行。")]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x00131C72 File Offset: 0x0012FE72
		// (set) Token: 0x06002C72 RID: 11378 RVA: 0x00131C7A File Offset: 0x0012FE7A
		[Description("在编辑状态时，按下一按键时执行。")]
		[o_00__("0622")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("A.编辑")]
		[o_oo_oOo__(4.3)]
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

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002C73 RID: 11379 RVA: 0x00131C83 File Offset: 0x0012FE83
		// (set) Token: 0x06002C74 RID: 11380 RVA: 0x00131C8B File Offset: 0x0012FE8B
		[o_00__("0623")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在编辑状态时，松开一按键时执行。")]
		[O0_O0O(true)]
		[Category("A.编辑")]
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

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x00131C94 File Offset: 0x0012FE94
		// (set) Token: 0x06002C76 RID: 11382 RVA: 0x00131C9C File Offset: 0x0012FE9C
		[o_00__("0642")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单击单元格按钮后执行。")]
		[Category("A.编辑")]
		[o_oo_oOo__(4.5)]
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

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x00131CA5 File Offset: 0x0012FEA5
		// (set) Token: 0x06002C78 RID: 11384 RVA: 0x00131CAD File Offset: 0x0012FEAD
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("B.数据")]
		[DisplayName("DataColChanging")]
		[o_00__("0624")]
		[Description("某一列的内容变化前执行，通常用于验证该列内容。")]
		[o_oo_oOo__(5.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002C79 RID: 11385 RVA: 0x00131CB6 File Offset: 0x0012FEB6
		// (set) Token: 0x06002C7A RID: 11386 RVA: 0x00131CBE File Offset: 0x0012FEBE
		[o_00__("0625")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[DisplayName("DataColChanged")]
		[O0_O0O(true)]
		[Category("B.数据")]
		[Description("某一列的内容变化后执行，通常用于执行一些特定的操作和计算。")]
		[o_oo_oOo__(6.0)]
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

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x00131CC7 File Offset: 0x0012FEC7
		// (set) Token: 0x06002C7C RID: 11388 RVA: 0x00131CCF File Offset: 0x0012FECF
		[o_00__("0628")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("保存某一行之前执行，通常用于对数据进行保存前的验证！。")]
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

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002C7D RID: 11389 RVA: 0x00131CD8 File Offset: 0x0012FED8
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x00131CE0 File Offset: 0x0012FEE0
		[o_00__("3755")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("保存某一行之后执行。")]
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

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x00131CE9 File Offset: 0x0012FEE9
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x00131CF1 File Offset: 0x0012FEF1
		[o_00__("0629")]
		[Category("C.增加行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Description("增加行之前执行。")]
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

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002C81 RID: 11393 RVA: 0x00131CFA File Offset: 0x0012FEFA
		// (set) Token: 0x06002C82 RID: 11394 RVA: 0x00131D02 File Offset: 0x0012FF02
		[Description("增加一行时执行，此时DataRow还处于孤立状态，并未真正增加到DataTable中。")]
		[o_00__("0630")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002C83 RID: 11395 RVA: 0x00131D0B File Offset: 0x0012FF0B
		// (set) Token: 0x06002C84 RID: 11396 RVA: 0x00131D13 File Offset: 0x0012FF13
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0631")]
		[Description("增加一行后执行，此时DataRow已经真正增加到DataTable中。")]
		[Category("C.增加行")]
		[o_oo_oOo__(10.0)]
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

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x00131D1C File Offset: 0x0012FF1C
		// (set) Token: 0x06002C86 RID: 11398 RVA: 0x00131D24 File Offset: 0x0012FF24
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0632")]
		[O0_O0O(true)]
		[Category("D.删除行")]
		[Description("删除行之前执行。")]
		[o_oo_oOo__(10.1)]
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

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06002C87 RID: 11399 RVA: 0x00131D2D File Offset: 0x0012FF2D
		// (set) Token: 0x06002C88 RID: 11400 RVA: 0x00131D35 File Offset: 0x0012FF35
		[o_00__("0633")]
		[Description("删除某一行时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("D.删除行")]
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

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002C89 RID: 11401 RVA: 0x00131D3E File Offset: 0x0012FF3E
		// (set) Token: 0x06002C8A RID: 11402 RVA: 0x00131D46 File Offset: 0x0012FF46
		[o_00__("0634")]
		[Category("D.删除行")]
		[Description("删除某一行之后执行。")]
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

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06002C8B RID: 11403 RVA: 0x00131D4F File Offset: 0x0012FF4F
		// (set) Token: 0x06002C8C RID: 11404 RVA: 0x00131D57 File Offset: 0x0012FF57
		[o_00__("0635")]
		[Category("E.锁定行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("行的锁定状态发生变化之前执行。")]
		[o_oo_oOo__(13.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002C8D RID: 11405 RVA: 0x00131D60 File Offset: 0x0012FF60
		// (set) Token: 0x06002C8E RID: 11406 RVA: 0x00131D68 File Offset: 0x0012FF68
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("E.锁定行")]
		[o_00__("0636")]
		[O0_O0O(true)]
		[Description("行的锁定状态发生变化之后执行。")]
		[o_oo_oOo__(14.0)]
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

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002C8F RID: 11407 RVA: 0x00131D71 File Offset: 0x0012FF71
		// (set) Token: 0x06002C90 RID: 11408 RVA: 0x00131D79 File Offset: 0x0012FF79
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0641")]
		[O0_O0O(true)]
		[Description("选择不同记录后执行，也就是Current属性发生变化后执行。")]
		[Category("F.选择")]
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

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x00131D82 File Offset: 0x0012FF82
		// (set) Token: 0x06002C92 RID: 11410 RVA: 0x00131D8A File Offset: 0x0012FF8A
		[o_00__("0640")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择不同行后执行，也就是Position属性发生变化后执行")]
		[Category("F.选择")]
		[o_oo_oOo__(15.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002C93 RID: 11411 RVA: 0x00131D93 File Offset: 0x0012FF93
		// (set) Token: 0x06002C94 RID: 11412 RVA: 0x00131D9B File Offset: 0x0012FF9B
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0644")]
		[Category("F.选择")]
		[Description("选择不同的单元格前执行，也就是表的RowSel、ColSel属性发生变化前执行。")]
		[o_oo_oOo__(16.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06002C95 RID: 11413 RVA: 0x00131DA4 File Offset: 0x0012FFA4
		// (set) Token: 0x06002C96 RID: 11414 RVA: 0x00131DAC File Offset: 0x0012FFAC
		[o_00__("0645")]
		[O0_O0O(true)]
		[Description("选择不同的单元格后执行，也就是表的RowSel、ColSel属性发生变化后执行。")]
		[Category("F.选择")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(16.1)]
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

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002C97 RID: 11415 RVA: 0x00131DB5 File Offset: 0x0012FFB5
		// (set) Token: 0x06002C98 RID: 11416 RVA: 0x00131DBD File Offset: 0x0012FFBD
		[Category("F.选择")]
		[o_00__("0646")]
		[Description("选择不同的区域前执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06002C99 RID: 11417 RVA: 0x00131DC6 File Offset: 0x0012FFC6
		// (set) Token: 0x06002C9A RID: 11418 RVA: 0x00131DCE File Offset: 0x0012FFCE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
		[Description("选择不同的区域后执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化后执行。")]
		[o_00__("0647")]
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

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06002C9B RID: 11419 RVA: 0x00131DD7 File Offset: 0x0012FFD7
		// (set) Token: 0x06002C9C RID: 11420 RVA: 0x00131DDF File Offset: 0x0012FFDF
		[Category("G.复选")]
		[Description("修改行复选框状态前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1639")]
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

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002C9D RID: 11421 RVA: 0x00131DE8 File Offset: 0x0012FFE8
		// (set) Token: 0x06002C9E RID: 11422 RVA: 0x00131DF0 File Offset: 0x0012FFF0
		[Description("修改行复选框状态后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("G.复选")]
		[o_00__("1640")]
		[o_oo_oOo__(19.1)]
		[O0_O0O(true)]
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

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002C9F RID: 11423 RVA: 0x00131DF9 File Offset: 0x0012FFF9
		// (set) Token: 0x06002CA0 RID: 11424 RVA: 0x00131E01 File Offset: 0x00130001
		[o_00__("1847")]
		[Category("H.调整")]
		[Description("移动行后执行。")]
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

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002CA1 RID: 11425 RVA: 0x00131E0A File Offset: 0x0013000A
		// (set) Token: 0x06002CA2 RID: 11426 RVA: 0x00131E12 File Offset: 0x00130012
		[o_00__("2271")]
		[Category("H.调整")]
		[Description("移动行前执行。")]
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

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002CA3 RID: 11427 RVA: 0x00131E1B File Offset: 0x0013001B
		// (set) Token: 0x06002CA4 RID: 11428 RVA: 0x00131E23 File Offset: 0x00130023
		[o_00__("0648")]
		[Description("拖动列之前发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("H.调整")]
		[o_oo_oOo__(19.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002CA5 RID: 11429 RVA: 0x00131E2C File Offset: 0x0013002C
		// (set) Token: 0x06002CA6 RID: 11430 RVA: 0x00131E34 File Offset: 0x00130034
		[Category("H.调整")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0649")]
		[Description("拖动列之后发生。")]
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

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002CA7 RID: 11431 RVA: 0x00131E3D File Offset: 0x0013003D
		// (set) Token: 0x06002CA8 RID: 11432 RVA: 0x00131E45 File Offset: 0x00130045
		[o_00__("0650")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("H.调整")]
		[Description("调整冻结区之前发生。")]
		[o_oo_oOo__(21.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002CA9 RID: 11433 RVA: 0x00131E4E File Offset: 0x0013004E
		// (set) Token: 0x06002CAA RID: 11434 RVA: 0x00131E56 File Offset: 0x00130056
		[o_00__("0651")]
		[Description("调整冻结区之后发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("H.调整")]
		[o_oo_oOo__(22.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002CAB RID: 11435 RVA: 0x00131E5F File Offset: 0x0013005F
		// (set) Token: 0x06002CAC RID: 11436 RVA: 0x00131E67 File Offset: 0x00130067
		[o_00__("0652")]
		[Category("H.调整")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("调整列宽之前发生。")]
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

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x00131E70 File Offset: 0x00130070
		// (set) Token: 0x06002CAE RID: 11438 RVA: 0x00131E78 File Offset: 0x00130078
		[Description("调整列宽之后发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0653")]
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

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002CAF RID: 11439 RVA: 0x00131E81 File Offset: 0x00130081
		// (set) Token: 0x06002CB0 RID: 11440 RVA: 0x00131E89 File Offset: 0x00130089
		[Category("H.调整")]
		[o_00__("0654")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Description("调整行高之前发生。")]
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

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x00131E92 File Offset: 0x00130092
		// (set) Token: 0x06002CB2 RID: 11442 RVA: 0x00131E9A File Offset: 0x0013009A
		[o_00__("0655")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("调整行高之后发生。")]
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

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x00131EA3 File Offset: 0x001300A3
		// (set) Token: 0x06002CB4 RID: 11444 RVA: 0x00131EAB File Offset: 0x001300AB
		[o_00__("0656")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x00131EB4 File Offset: 0x001300B4
		// (set) Token: 0x06002CB6 RID: 11446 RVA: 0x00131EBC File Offset: 0x001300BC
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1952")]
		[O0_O0O(true)]
		[Description("绘制某一行之前执行，通常用于动态设置行高。")]
		[Category("I.绘制")]
		[o_oo_oOo__(28.1)]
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

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x00131EC5 File Offset: 0x001300C5
		// (set) Token: 0x06002CB8 RID: 11448 RVA: 0x00131ECD File Offset: 0x001300CD
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2057")]
		[O0_O0O(true)]
		[Description("重新加载数据之前执行。")]
		[Category("J.加载")]
		[o_oo_oOo__(29.0)]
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

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x00131ED6 File Offset: 0x001300D6
		// (set) Token: 0x06002CBA RID: 11450 RVA: 0x00131EDE File Offset: 0x001300DE
		[Description("重新加载数据之后执行。")]
		[o_00__("2058")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("J.加载")]
		[o_oo_oOo__(30.0)]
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

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x00131EE7 File Offset: 0x001300E7
		// (set) Token: 0x06002CBC RID: 11452 RVA: 0x00131EEF File Offset: 0x001300EF
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("2059")]
		[Description("筛选数据之前执行。")]
		[Category("K.筛选")]
		[o_oo_oOo__(31.0)]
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

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x00131EF8 File Offset: 0x001300F8
		// (set) Token: 0x06002CBE RID: 11454 RVA: 0x00131F00 File Offset: 0x00130100
		[Category("K.筛选")]
		[Description("筛选数据之后执行。")]
		[o_00__("2060")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x00131F09 File Offset: 0x00130109
		// (set) Token: 0x06002CC0 RID: 11456 RVA: 0x00131F11 File Offset: 0x00130111
		[Description("数据排序之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("L.排序")]
		[O0_O0O(true)]
		[o_00__("2061")]
		[o_oo_oOo__(33.0)]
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

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002CC1 RID: 11457 RVA: 0x00131F1A File Offset: 0x0013011A
		// (set) Token: 0x06002CC2 RID: 11458 RVA: 0x00131F22 File Offset: 0x00130122
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2062")]
		[Description("数据排序之后执行。")]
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

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x00131F2B File Offset: 0x0013012B
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x00131F33 File Offset: 0x00130133
		[Category("M.鼠标与键盘")]
		[Description("双击单元格后执行。")]
		[o_00__("1499")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x00131F3C File Offset: 0x0013013C
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x00131F44 File Offset: 0x00130144
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("M.鼠标与键盘")]
		[o_00__("2386")]
		[Description("单击单元格后执行。")]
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

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x00131F4D File Offset: 0x0013014D
		// (set) Token: 0x06002CC8 RID: 11464 RVA: 0x00131F55 File Offset: 0x00130155
		[Category("M.鼠标与键盘")]
		[o_00__("2678")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("鼠标进入某个单元格的时候执行。")]
		[o_oo_oOo__(37.5)]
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

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002CC9 RID: 11465 RVA: 0x00131F5E File Offset: 0x0013015E
		// (set) Token: 0x06002CCA RID: 11466 RVA: 0x00131F66 File Offset: 0x00130166
		[o_00__("2679")]
		[Description("鼠标离开某个单元格的时候执行。")]
		[Category("M.鼠标与键盘")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x00131F6F File Offset: 0x0013016F
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x00131F77 File Offset: 0x00130177
		[Category("M.鼠标与键盘")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("鼠标停留在某个单元格的时候执行。")]
		[o_00__("3750")]
		[o_oo_oOo__(37.55)]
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

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002CCD RID: 11469 RVA: 0x00131F80 File Offset: 0x00130180
		// (set) Token: 0x06002CCE RID: 11470 RVA: 0x00131F88 File Offset: 0x00130188
		[Description("双击行头时执行。")]
		[o_00__("2929")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.6)]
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

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002CCF RID: 11471 RVA: 0x00131F91 File Offset: 0x00130191
		// (set) Token: 0x06002CD0 RID: 11472 RVA: 0x00131F99 File Offset: 0x00130199
		[o_00__("1642")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("压下按键时执行")]
		[o_oo_oOo__(38.0)]
		[Category("M.鼠标与键盘")]
		[O0_O0O(true)]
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

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002CD1 RID: 11473 RVA: 0x00131FA2 File Offset: 0x001301A2
		// (set) Token: 0x06002CD2 RID: 11474 RVA: 0x00131FAA File Offset: 0x001301AA
		[Category("M.鼠标与键盘")]
		[o_00__("1643")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("松开按键执行")]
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

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06002CD3 RID: 11475 RVA: 0x00131FB3 File Offset: 0x001301B3
		// (set) Token: 0x06002CD4 RID: 11476 RVA: 0x00131FBB File Offset: 0x001301BB
		[o_00__("2210")]
		[Category("N.附件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Description("向图片列或文件列添加文件的时候执行。")]
		[o_oo_oOo__(35.1)]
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

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x00131FC4 File Offset: 0x001301C4
		// (set) Token: 0x06002CD6 RID: 11478 RVA: 0x00131FCC File Offset: 0x001301CC
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2637")]
		[Description("打开附件文件或者图片的时候执行")]
		[O0_O0O(true)]
		[Category("N.附件")]
		[o_oo_oOo__(35.2)]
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

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002CD7 RID: 11479 RVA: 0x00131FD5 File Offset: 0x001301D5
		// (set) Token: 0x06002CD8 RID: 11480 RVA: 0x00131FDD File Offset: 0x001301DD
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

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x00131FE6 File Offset: 0x001301E6
		// (set) Token: 0x06002CDA RID: 11482 RVA: 0x00131FEE File Offset: 0x001301EE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2716")]
		[Description("删除附件文件或图片的时候执行")]
		[Category("N.附件")]
		[o_oo_oOo__(35.3)]
		[O0_O0O(true)]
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

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002CDB RID: 11483 RVA: 0x00131FF7 File Offset: 0x001301F7
		// (set) Token: 0x06002CDC RID: 11484 RVA: 0x00131FFF File Offset: 0x001301FF
		[Category("O.杂项")]
		[Description("加载表设置后执行，可以在此处添加代码，对表和列的属性进行设置。")]
		[o_00__("0661")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(35.0)]
		[O0_O0O(true)]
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

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002CDD RID: 11485 RVA: 0x00132008 File Offset: 0x00130208
		// (set) Token: 0x06002CDE RID: 11486 RVA: 0x00132010 File Offset: 0x00130210
		[o_00__("0662")]
		[Category("O.杂项")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(36.0)]
		[Description("显示快捷菜单之前执行，可以在此禁止显示快捷菜单，或更改要显示的快捷菜单。")]
		[O0_O0O(true)]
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

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002CDF RID: 11487 RVA: 0x00132019 File Offset: 0x00130219
		// (set) Token: 0x06002CE0 RID: 11488 RVA: 0x00132021 File Offset: 0x00130221
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2357")]
		[Description("滚动表格后执行")]
		[o_oo_oOo__(40.0)]
		[Category("O.杂项")]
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

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x0013202A File Offset: 0x0013022A
		// (set) Token: 0x06002CE2 RID: 11490 RVA: 0x00132037 File Offset: 0x00130237
		[DefaultValue(true)]
		[DisplayName("允许拖动列")]
		[Description("是否可以利用鼠标拖动列标题来调整列位置。")]
		[o_oo_oOo__(2.0)]
		[Category("鼠标")]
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

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x00132045 File Offset: 0x00130245
		// (set) Token: 0x06002CE4 RID: 11492 RVA: 0x00132052 File Offset: 0x00130252
		[Description("是否可以利用鼠标拖动来调整冻结列数。")]
		[Category("鼠标")]
		[DisplayName("允许冻结列")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(true)]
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

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06002CE5 RID: 11493 RVA: 0x00132060 File Offset: 0x00130260
		// (set) Token: 0x06002CE6 RID: 11494 RVA: 0x0013206D File Offset: 0x0013026D
		[Category("鼠标")]
		[DisplayName("允许调整列宽")]
		[o_oo_oOo__(4.0)]
		[Description("是否可以利用鼠标拖动来调整列宽。")]
		[DefaultValue(true)]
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

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06002CE7 RID: 11495 RVA: 0x0013207B File Offset: 0x0013027B
		// (set) Token: 0x06002CE8 RID: 11496 RVA: 0x00132088 File Offset: 0x00130288
		[Description("是否可以利用鼠标拖动来调整行高。")]
		[DefaultValue(true)]
		[o_oo_oOo__(5.0)]
		[Category("鼠标")]
		[DisplayName("允许调整行高")]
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

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x00132096 File Offset: 0x00130296
		// (set) Token: 0x06002CEA RID: 11498 RVA: 0x001320A3 File Offset: 0x001302A3
		[DefaultValue(false)]
		[o_oo_oOo__(6.0)]
		[Category("鼠标")]
		[DisplayName("允许分别调整行高")]
		[Description("用鼠标调整行高时，是否可以分别调整没每一行的高度。")]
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

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002CEB RID: 11499 RVA: 0x001320B1 File Offset: 0x001302B1
		// (set) Token: 0x06002CEC RID: 11500 RVA: 0x001320BE File Offset: 0x001302BE
		[DisplayName("允许编辑")]
		[o_oo_oOo__(-1.0)]
		[DefaultValue(true)]
		[Category("操作")]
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

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x001320CC File Offset: 0x001302CC
		// (set) Token: 0x06002CEE RID: 11502 RVA: 0x001320D9 File Offset: 0x001302D9
		[o_oo_oOo__(-0.9)]
		[DefaultValue(0)]
		[Category("操作")]
		[DisplayName("保持编辑状态")]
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

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002CEF RID: 11503 RVA: 0x001320E7 File Offset: 0x001302E7
		// (set) Token: 0x06002CF0 RID: 11504 RVA: 0x001320F4 File Offset: 0x001302F4
		[Category("操作")]
		[o_oo_oOo__(7.0)]
		[DisplayName("允许增加行")]
		[DefaultValue(true)]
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

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002CF1 RID: 11505 RVA: 0x00132102 File Offset: 0x00130302
		// (set) Token: 0x06002CF2 RID: 11506 RVA: 0x0013210F File Offset: 0x0013030F
		[Category("操作")]
		[o_oo_oOo__(7.1)]
		[DisplayName("自动增加行")]
		[DefaultValue(false)]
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

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002CF3 RID: 11507 RVA: 0x0013211D File Offset: 0x0013031D
		// (set) Token: 0x06002CF4 RID: 11508 RVA: 0x0013212A File Offset: 0x0013032A
		[Category("操作")]
		[o_oo_oOo__(8.0)]
		[DisplayName("允许删除行")]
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

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002CF5 RID: 11509 RVA: 0x00132138 File Offset: 0x00130338
		// (set) Token: 0x06002CF6 RID: 11510 RVA: 0x00132145 File Offset: 0x00130345
		[o_oo_oOo__(9.0)]
		[DisplayName("允许锁定行")]
		[DefaultValue(true)]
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

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x00132153 File Offset: 0x00130353
		// (set) Token: 0x06002CF8 RID: 11512 RVA: 0x00132160 File Offset: 0x00130360
		[DisplayName("允许解锁行")]
		[o_oo_oOo__(10.0)]
		[DefaultValue(true)]
		[Category("操作")]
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

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06002CF9 RID: 11513 RVA: 0x0013216E File Offset: 0x0013036E
		// (set) Token: 0x06002CFA RID: 11514 RVA: 0x0013217B File Offset: 0x0013037B
		[o_oo_oOo__(10.1)]
		[Description("设为False，将禁止用户复制粘贴表中数据，防止重要数据被非法复制。")]
		[DisplayName("允许复制粘贴")]
		[Category("操作")]
		[DefaultValue(true)]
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

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06002CFB RID: 11515 RVA: 0x00132189 File Offset: 0x00130389
		// (set) Token: 0x06002CFC RID: 11516 RVA: 0x00132196 File Offset: 0x00130396
		[Category("操作")]
		[o_oo_oOo__(10.2)]
		[DisplayName("允许初始化")]
		[DefaultValue(true)]
		[Description("设为False，将禁止用户初始化此表。")]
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

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002CFD RID: 11517 RVA: 0x001321A4 File Offset: 0x001303A4
		// (set) Token: 0x06002CFE RID: 11518 RVA: 0x001321B1 File Offset: 0x001303B1
		[Description("设为False，将禁止用户重定向此表。")]
		[DisplayName("允许重定向")]
		[DefaultValue(true)]
		[Category("操作")]
		[o_oo_oOo__(10.2)]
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

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002CFF RID: 11519 RVA: 0x001321BF File Offset: 0x001303BF
		// (set) Token: 0x06002D00 RID: 11520 RVA: 0x001321CC File Offset: 0x001303CC
		[DefaultValue(false)]
		[Description("是否允许用户直接通过菜单筛选后台数据。")]
		[DisplayName("分页后台筛选")]
		[o_oo_oOo__(15.0)]
		[Category("操作")]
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

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x001321DA File Offset: 0x001303DA
		// (set) Token: 0x06002D02 RID: 11522 RVA: 0x001321E7 File Offset: 0x001303E7
		[Category("操作")]
		[Description("是否在删除行之前提示用户确认。")]
		[DefaultValue(true)]
		[DisplayName("删除行需要确认")]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06002D03 RID: 11523 RVA: 0x001321F5 File Offset: 0x001303F5
		// (set) Token: 0x06002D04 RID: 11524 RVA: 0x00132202 File Offset: 0x00130402
		[Category("操作")]
		[DisplayName("按回车键向下移动")]
		[DefaultValue(false)]
		[o_oo_oOo__(13.0)]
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

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06002D05 RID: 11525 RVA: 0x00132210 File Offset: 0x00130410
		// (set) Token: 0x06002D06 RID: 11526 RVA: 0x0013221D File Offset: 0x0013041D
		[DisplayName("按Tab键向下移动")]
		[Category("操作")]
		[o_oo_oOo__(14.0)]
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

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x0013222C File Offset: 0x0013042C
		// (set) Token: 0x06002D08 RID: 11528 RVA: 0x0013223A File Offset: 0x0013043A
		[ooOO_0o__oO(true)]
		[Browsable(false)]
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

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x0013223C File Offset: 0x0013043C
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x00132249 File Offset: 0x00130449
		[DisplayName("表格样式")]
		[Category("杂项")]
		[o_oo_oOo__(-1.0)]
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

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002D0B RID: 11531 RVA: 0x00132257 File Offset: 0x00130457
		// (set) Token: 0x06002D0C RID: 11532 RVA: 0x00132264 File Offset: 0x00130464
		[Category("杂项")]
		[DisplayName("启用多层表头")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(true)]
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

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002D0D RID: 11533 RVA: 0x00132272 File Offset: 0x00130472
		// (set) Token: 0x06002D0E RID: 11534 RVA: 0x0013227F File Offset: 0x0013047F
		[o_oo_oOo__(2.0)]
		[DisplayName("自定义图标")]
		[Category("杂项")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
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

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x0013228D File Offset: 0x0013048D
		// (set) Token: 0x06002D10 RID: 11536 RVA: 0x0013229A File Offset: 0x0013049A
		[Browsable(false)]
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

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06002D11 RID: 11537 RVA: 0x001322A8 File Offset: 0x001304A8
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public static bool Connected
		{
			get
			{
				return DataTableProperty.o_0._o___O_O.;
			}
		}

		// Token: 0x040011BC RID: 4540
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x040011BD RID: 4541
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011BE RID: 4542
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011BF RID: 4543
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C0 RID: 4544
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C1 RID: 4545
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C2 RID: 4546
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C3 RID: 4547
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C4 RID: 4548
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C5 RID: 4549
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C6 RID: 4550
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C7 RID: 4551
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C8 RID: 4552
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011C9 RID: 4553
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011CA RID: 4554
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011CB RID: 4555
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011CC RID: 4556
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011CD RID: 4557
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011CE RID: 4558
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011CF RID: 4559
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D0 RID: 4560
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D1 RID: 4561
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D2 RID: 4562
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D3 RID: 4563
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D4 RID: 4564
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D5 RID: 4565
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D6 RID: 4566
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D7 RID: 4567
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D8 RID: 4568
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011D9 RID: 4569
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011DA RID: 4570
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011DB RID: 4571
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011DC RID: 4572
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011DD RID: 4573
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011DE RID: 4574
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011DF RID: 4575
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E0 RID: 4576
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E1 RID: 4577
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E2 RID: 4578
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E3 RID: 4579
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E4 RID: 4580
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E5 RID: 4581
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E6 RID: 4582
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E7 RID: 4583
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E8 RID: 4584
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011E9 RID: 4585
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011EA RID: 4586
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011EB RID: 4587
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011EC RID: 4588
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011ED RID: 4589
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011EE RID: 4590
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011EF RID: 4591
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F0 RID: 4592
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F1 RID: 4593
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F2 RID: 4594
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F3 RID: 4595
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F4 RID: 4596
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F5 RID: 4597
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F6 RID: 4598
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F7 RID: 4599
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F8 RID: 4600
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011F9 RID: 4601
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011FA RID: 4602
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011FB RID: 4603
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011FC RID: 4604
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011FD RID: 4605
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040011FE RID: 4606
		private int <<EMPTY_NAME>>;

		// Token: 0x040011FF RID: 4607
		private int <<EMPTY_NAME>>;

		// Token: 0x04001200 RID: 4608
		private string <<EMPTY_NAME>>;

		// Token: 0x04001201 RID: 4609
		private static bool <<EMPTY_NAME>> = true;
	}
}
