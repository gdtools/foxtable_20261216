using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200047E RID: 1150
	[O000o00("Ribbon")]
	internal class Ribbon
	{
		// Token: 0x06004E71 RID: 20081 RVA: 0x00237DF8 File Offset: 0x00235FF8
		public Ribbon(DataTable A_0)
		{
			this.o_O.O_0_. = VisualStyleEnum.Office2007Blue;
			this.o_O.O_0_. = "Foxtable";
			this.o.00oo_o. = true;
			this.oOo.0o___OO00. = false;
			this.Oo_Ooo.0oooO0. = false;
			this.ooooO0.00o0o. = false;
			this.Oo__0OoO_oO.0_. = new ContextMenuCollection();
			this.Oo__0OoO_oO.0_. = new RibbonTabCollection();
			this.Oo__0OoO_oO.0_. = new RibbonTopTabCollection();
			this.oo.0_oO__o0o0. = A_0;
			this.O.0_o__o.();
		}

		// Token: 0x06004E72 RID: 20082 RVA: 0x00237E68 File Offset: 0x00236068
		internal void <<EMPTY_NAME>>()
		{
			DataRow[] array = this.DataTable.Select("[Type] = " + Conversions.ToString(0));
			if (array.Length == 0)
			{
				this.Oo__0OoO_oO.0_. = this.DataTable.NewRow();
				this.Oo__0OoO_oO.0_.["Key"] = ShareLibriay.GetRandString(8);
				this.Oo__0OoO_oO.0_.["Type"] = RibbonItemTypeEnum.Ribbon;
				this.DataTable.Rows.Add(this.Oo__0OoO_oO.0_.);
			}
			else
			{
				this.Oo__0OoO_oO.0_. = array[0];
				O__OO0__O.oO_OO0.OOoOO.(this, this.Oo__0OoO_oO.0_., false);
			}
			array = this.DataTable.Select("[Type] = " + Conversions.ToString(2));
			if (array.Length == 0)
			{
				this.O_.00___oOoo0. = this.DataTable.NewRow();
				this.O_.00___oOoo0.["Key"] = ShareLibriay.GetRandString(8);
				this.O_.00___oOoo0.["Type"] = RibbonItemTypeEnum.QAT;
				this.DataTable.Rows.Add(this.O_.00___oOoo0.);
			}
			else
			{
				this.O_.00___oOoo0. = array[0];
			}
			this.Oo__0OoO_oO.0_. = new RibbonQat(this.O_.00___oOoo0.);
			array = this.DataTable.Select("[Type] = " + Conversions.ToString(3));
			if (array.Length == 0)
			{
				this.OO__.0Oo0o. = this.DataTable.NewRow();
				this.OO__.0Oo0o.["Key"] = ShareLibriay.GetRandString(8);
				this.OO__.0Oo0o.["Type"] = RibbonItemTypeEnum.ConfigBar;
				this.DataTable.Rows.Add(this.OO__.0Oo0o.);
			}
			else
			{
				this.OO__.0Oo0o. = array[0];
			}
			this.o_O.O_0_. = new RibbonConfigToolBar(this.OO__.0Oo0o.);
			array = this.DataTable.Select("[Type] = " + Conversions.ToString(35));
			if (array.Length == 0)
			{
				this.oO_.0o0_o. = this.DataTable.NewRow();
				this.oO_.0o0_o.["Key"] = ShareLibriay.GetRandString(8);
				this.oO_.0o0_o.["Type"] = RibbonItemTypeEnum.TopToolBar;
				this.DataTable.Rows.Add(this.oO_.0o0_o.);
			}
			else
			{
				this.oO_.0o0_o. = array[0];
			}
			this.Oo__0OoO_oO.0_. = new RibbonTopToolBar(this.oO_.0o0_o.);
			if (O__OO0__O.O0O0.o_. == null)
			{
				O__OO0__O.O0O0.o_. = new bool?(this.O.0_o__o.());
			}
			array = this.DataTable.Select("[Type] = " + Conversions.ToString(36));
			if (array.Length == 0)
			{
				this.OOO_0o0.0_. = this.DataTable.NewRow();
				this.OOO_0o0.0_.["Key"] = ShareLibriay.GetRandString(8);
				this.OOO_0o0.0_.["Type"] = RibbonItemTypeEnum.BottomToolBar;
				this.DataTable.Rows.Add(this.OOO_0o0.0_.);
			}
			else
			{
				this.OOO_0o0.0_. = array[0];
			}
			this.o_O.O_0_. = new RibbonBottomToolBar(this.OOO_0o0.0_.);
			array = this.DataTable.Select("[Type] = " + Conversions.ToString(1));
			if (array.Length == 0)
			{
				this.O000Oooo.__O_. = this.DataTable.NewRow();
				this.O000Oooo.__O_.["Key"] = ShareLibriay.GetRandString(8);
				this.O000Oooo.__O_.["Type"] = RibbonItemTypeEnum.ApplicationMenu;
				this.DataTable.Rows.Add(this.O000Oooo.__O_.);
			}
			else
			{
				this.O000Oooo.__O_. = array[0];
			}
			this.o_O.O_0_. = new RibbonApplicationMenu(this.O000Oooo.__O_.);
		}

		// Token: 0x06004E73 RID: 20083 RVA: 0x002381F4 File Offset: 0x002363F4
		internal bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = SysInfo.dmstring;
				IL_10:
				num2 = 3;
				text = O__OO0__O.O.__.(text);
				IL_1B:
				num2 = 4;
				string[] array = text.Split(new char[]
				{
					'|'
				});
				IL_31:
				num2 = 5;
				string typeName = array[0];
				IL_39:
				num2 = 6;
				string name = array[1];
				IL_41:
				num2 = 7;
				string name2 = array[2];
				IL_49:
				num2 = 8;
				Type type = Type.GetType(typeName, true);
				IL_55:
				num2 = 9;
				PropertyInfo property = type.GetProperty(name, BindingFlags.Static | BindingFlags.Public);
				IL_65:
				num2 = 10;
				object objectValue = RuntimeHelpers.GetObjectValue(property.GetValue(null, null));
				IL_78:
				num2 = 11;
				PropertyInfo property2 = type.GetProperty(name2, BindingFlags.Instance | BindingFlags.Public);
				IL_88:
				num2 = 12;
				object objectValue2 = RuntimeHelpers.GetObjectValue(property2.GetValue(RuntimeHelpers.GetObjectValue(objectValue), null));
				IL_A1:
				num2 = 13;
				result = (objectValue2 != null);
				IL_AA:
				goto IL_134;
				IL_AF:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_F5:
				goto IL_129;
				IL_F7:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_107:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_F7;
			}
			IL_129:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_134:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x0023835C File Offset: 0x0023655C
		internal void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = o0oO0O0_0__.o0.oO_oo_o.();
			string str = "{";
			string str2 = "}";
			a_ = OooOOoOOo.OoO___._O0.();
			if (A_0 == this.Oo__0OoO_oO.0_.)
			{
				this.O_.00___oOoo0.["Property"] = O__OO0__O.O.__.(this.Oo__0OoO_oO.0_., false, '\v', false);
				this.O_.00___oOoo0.["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.Oo__0OoO_oO.0_., true, '\v', false), o0oO0O0_0__.o0.oO_oo_o.(), a_) + str2;
			}
			if (A_0 == this.o_O.O_0_.)
			{
				this.O000Oooo.__O_.["Property"] = O__OO0__O.O.__.(this.o_O.O_0_., false, '\v', false);
				this.O000Oooo.__O_.["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.o_O.O_0_., true, '\v', false), o0oO0O0_0__.o0.oO_oo_o.(), a_) + str2;
			}
			if (A_0 == this.o_O.O_0_.)
			{
				this.OO__.0Oo0o.["Property"] = O__OO0__O.O.__.(this.o_O.O_0_., false, '\v', false);
				this.OO__.0Oo0o.["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.o_O.O_0_., true, '\v', false), o0oO0O0_0__.o0.oO_oo_o.(), a_) + str2;
			}
			if (A_0 == this.Oo__0OoO_oO.0_.)
			{
				this.oO_.0o0_o.["Property"] = O__OO0__O.O.__.(this.Oo__0OoO_oO.0_., false, '\v', false);
				this.oO_.0o0_o.["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.Oo__0OoO_oO.0_., true, '\v', false), o0oO0O0_0__.o0.oO_oo_o.(), a_) + str2;
			}
			if (A_0 == this.o_O.O_0_.)
			{
				this.OOO_0o0.0_.["Property"] = O__OO0__O.O.__.(this.o_O.O_0_., false, '\v', false);
				this.OOO_0o0.0_.["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.o_O.O_0_., true, '\v', false), o0oO0O0_0__.o0.oO_oo_o.(), a_) + str2;
			}
			if (A_0 == this)
			{
				this.Oo__0OoO_oO.0_.["Property"] = O__OO0__O.O.__.(this, false, '\v', false);
				this.Oo__0OoO_oO.0_.["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this, true, '\v', false), o0oO0O0_0__.o0.oO_oo_o.(), a_) + str2;
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06004E75 RID: 20085 RVA: 0x00238594 File Offset: 0x00236794
		internal DataTable DataTable
		{
			get
			{
				return this.oo.0_oO__o0o0.;
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06004E76 RID: 20086 RVA: 0x0023859C File Offset: 0x0023679C
		// (set) Token: 0x06004E77 RID: 20087 RVA: 0x002385A4 File Offset: 0x002367A4
		[Category("属性")]
		[o_oo_oOo__(1.0)]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				return this.o_O.O_0_.;
			}
			set
			{
				this.o_O.O_0_. = value;
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06004E78 RID: 20088 RVA: 0x002385AD File Offset: 0x002367AD
		// (set) Token: 0x06004E79 RID: 20089 RVA: 0x002385B5 File Offset: 0x002367B5
		[DisplayName("图标")]
		[o_oo_oOo__(3.0)]
		[Description("一个32*32尺寸的图标，或者对应大小的图片。")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("属性")]
		public string Image
		{
			get
			{
				return this.Ooo0_.O.;
			}
			set
			{
				this.Ooo0_.O. = value;
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06004E7A RID: 20090 RVA: 0x002385BE File Offset: 0x002367BE
		// (set) Token: 0x06004E7B RID: 20091 RVA: 0x002385C6 File Offset: 0x002367C6
		[o_oo_oOo__(3.1)]
		[Category("属性")]
		[DefaultValue(false)]
		[DisplayName("允许最小化")]
		public bool AllowMinimize
		{
			get
			{
				return this.Oo_Ooo.0oooO0.;
			}
			set
			{
				this.Oo_Ooo.0oooO0. = value;
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06004E7C RID: 20092 RVA: 0x002385CF File Offset: 0x002367CF
		// (set) Token: 0x06004E7D RID: 20093 RVA: 0x002385D7 File Offset: 0x002367D7
		[DisplayName("默认最小化")]
		[o_oo_oOo__(3.11)]
		[DefaultValue(false)]
		[Category("属性")]
		public bool Minimized
		{
			get
			{
				return this.oOo.0o___OO00.;
			}
			set
			{
				this.oOo.0o___OO00. = value;
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06004E7E RID: 20094 RVA: 0x002385E0 File Offset: 0x002367E0
		// (set) Token: 0x06004E7F RID: 20095 RVA: 0x002385E8 File Offset: 0x002367E8
		[o_oo_oOo__(3.2)]
		[DisplayName("显示文件名")]
		[Description("是否在标题栏显示当前打开文件的名称。")]
		[DefaultValue(true)]
		[Category("属性")]
		public bool ShowFileName
		{
			get
			{
				return this.o.00oo_o.;
			}
			set
			{
				this.o.00oo_o. = value;
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06004E80 RID: 20096 RVA: 0x002385F1 File Offset: 0x002367F1
		// (set) Token: 0x06004E81 RID: 20097 RVA: 0x002385F9 File Offset: 0x002367F9
		[o_oo_oOo__(4.0)]
		[DisplayName("隐藏功能区标题")]
		[DefaultValue(false)]
		[Category("属性")]
		public bool HideTabHederRow
		{
			get
			{
				return this.ooooO0.00o0o.;
			}
			set
			{
				this.ooooO0.00o0o. = value;
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06004E82 RID: 20098 RVA: 0x00238602 File Offset: 0x00236802
		// (set) Token: 0x06004E83 RID: 20099 RVA: 0x0023860A File Offset: 0x0023680A
		[o_oo_oOo__(5.0)]
		[Category("属性")]
		[Description("指定负责菜单设计的用户")]
		[TypeConverter(typeof(Oo0O0O0O))]
		[DisplayName("责任设计者")]
		public string Developer
		{
			get
			{
				return this.OoO_o00_O0.O.;
			}
			set
			{
				this.OoO_o00_O0.O. = value;
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06004E84 RID: 20100 RVA: 0x00238613 File Offset: 0x00236813
		// (set) Token: 0x06004E85 RID: 20101 RVA: 0x0023861B File Offset: 0x0023681B
		[o_00__("1129")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
		[Description("单击某按钮后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString Click
		{
			get
			{
				return this.O0_oO._.;
			}
			set
			{
				this.O0_oO._. = value;
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x06004E86 RID: 20102 RVA: 0x00238624 File Offset: 0x00236824
		// (set) Token: 0x06004E87 RID: 20103 RVA: 0x0023862C File Offset: 0x0023682C
		[o_00__("1129")]
		[Category("全局事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Browsable(false)]
		[o_oo_oOo__(2.0)]
		[O0_O0O(true)]
		[Description("双击某按钮后执行。")]
		public EventString DoubleClick
		{
			get
			{
				return this.OoO_o00_O0.O.;
			}
			set
			{
				this.OoO_o00_O0.O. = value;
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06004E88 RID: 20104 RVA: 0x00238635 File Offset: 0x00236835
		// (set) Token: 0x06004E89 RID: 20105 RVA: 0x0023863D File Offset: 0x0023683D
		[Category("全局事件")]
		[o_oo_oOo__(3.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("某编辑框取消修改后执行。")]
		[o_00__("1129")]
		[O0_O0O(true)]
		public EventString ChangeCanceled
		{
			get
			{
				return this.Oo0_o_0o0_._O.;
			}
			set
			{
				this.Oo0_o_0o0_._O. = value;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06004E8A RID: 20106 RVA: 0x00238646 File Offset: 0x00236846
		// (set) Token: 0x06004E8B RID: 20107 RVA: 0x0023864E File Offset: 0x0023684E
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("某编辑框提交修改后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
		public EventString ChangeCommitted
		{
			get
			{
				return this.OOo._O_0OO.;
			}
			set
			{
				this.OOo._O_0OO. = value;
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06004E8C RID: 20108 RVA: 0x00238657 File Offset: 0x00236857
		// (set) Token: 0x06004E8D RID: 20109 RVA: 0x0023865F File Offset: 0x0023685F
		[Category("全局事件")]
		[o_00__("1129")]
		[Description("某编辑框内容改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[O0_O0O(true)]
		public EventString TextChanged
		{
			get
			{
				return this.O000Oooo.__O_.;
			}
			set
			{
				this.O000Oooo.__O_. = value;
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06004E8E RID: 20110 RVA: 0x00238668 File Offset: 0x00236868
		// (set) Token: 0x06004E8F RID: 20111 RVA: 0x00238670 File Offset: 0x00236870
		[Description("某编辑框获得输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1129")]
		[Category("全局事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(6.0)]
		public EventString GotFocus
		{
			get
			{
				return this.O___o0o.0_0.;
			}
			set
			{
				this.O___o0o.0_0. = value;
			}
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06004E90 RID: 20112 RVA: 0x00238679 File Offset: 0x00236879
		// (set) Token: 0x06004E91 RID: 20113 RVA: 0x00238681 File Offset: 0x00236881
		[Category("全局事件")]
		[o_00__("1129")]
		[Description("某编辑框失去输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(7.0)]
		public EventString LostFocus
		{
			get
			{
				return this.O_o0oOO0Oo.O0.;
			}
			set
			{
				this.O_o0oOO0Oo.O0. = value;
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06004E92 RID: 20114 RVA: 0x0023868A File Offset: 0x0023688A
		// (set) Token: 0x06004E93 RID: 20115 RVA: 0x00238692 File Offset: 0x00236892
		[o_oo_oOo__(9.0)]
		[Description("某检查框的选中状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1129")]
		[Category("全局事件")]
		[O0_O0O(true)]
		public EventString CheckedChanged
		{
			get
			{
				return this.O00_oo__0.o0.;
			}
			set
			{
				this.O00_oo__0.o0. = value;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06004E94 RID: 20116 RVA: 0x0023869B File Offset: 0x0023689B
		// (set) Token: 0x06004E95 RID: 20117 RVA: 0x002386A3 File Offset: 0x002368A3
		[o_00__("1129")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("某状态按钮的状态改变后执行。")]
		[Category("全局事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(10.0)]
		public EventString PressedChanged
		{
			get
			{
				return this.o.O_O_.;
			}
			set
			{
				this.o.O_O_. = value;
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06004E96 RID: 20118 RVA: 0x002386AC File Offset: 0x002368AC
		// (set) Token: 0x06004E97 RID: 20119 RVA: 0x002386B4 File Offset: 0x002368B4
		[Category("全局事件")]
		[o_00__("1129")]
		[Description("在状态分组中，某一个状态按钮的状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(11.0)]
		public EventString PressedButtonChanged
		{
			get
			{
				return this.oO.00O0.;
			}
			set
			{
				this.oO.00O0. = value;
			}
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06004E98 RID: 20120 RVA: 0x002386BD File Offset: 0x002368BD
		// (set) Token: 0x06004E99 RID: 20121 RVA: 0x002386C5 File Offset: 0x002368C5
		[Category("全局事件")]
		[o_00__("1129")]
		[Description("在某组合框中选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(12.0)]
		[O0_O0O(true)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.o0__0000O0o.oo.;
			}
			set
			{
				this.o0__0000O0o.oo. = value;
			}
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06004E9A RID: 20122 RVA: 0x002386CE File Offset: 0x002368CE
		// (set) Token: 0x06004E9B RID: 20123 RVA: 0x002386D6 File Offset: 0x002368D6
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("打开下拉列表或菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(13.0)]
		public EventString DropDown
		{
			get
			{
				return this.O0OOo.__.;
			}
			set
			{
				this.O0OOo.__. = value;
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06004E9C RID: 20124 RVA: 0x002386DF File Offset: 0x002368DF
		// (set) Token: 0x06004E9D RID: 20125 RVA: 0x002386E7 File Offset: 0x002368E7
		[o_00__("1129")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
		[Description("关闭下拉列表或菜单的时候执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(14.0)]
		public EventString DropDownClosed
		{
			get
			{
				return this.oO._0O_0.;
			}
			set
			{
				this.oO._0O_0. = value;
			}
		}

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06004E9E RID: 20126 RVA: 0x002386F0 File Offset: 0x002368F0
		// (set) Token: 0x06004E9F RID: 20127 RVA: 0x002386F8 File Offset: 0x002368F8
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("单击某分组的对话按钮后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(15.0)]
		public EventString DialogLauncherClick
		{
			get
			{
				return this.O_0.00_o_o.;
			}
			set
			{
				this.O_0.00_o_o. = value;
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06004EA0 RID: 20128 RVA: 0x00238701 File Offset: 0x00236901
		// (set) Token: 0x06004EA1 RID: 20129 RVA: 0x00238709 File Offset: 0x00236909
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("选择某功能区后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(16.0)]
		public EventString SelectTab
		{
			get
			{
				return this.oO.0oO_.;
			}
			set
			{
				this.oO.0oO_. = value;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06004EA2 RID: 20130 RVA: 0x00238712 File Offset: 0x00236912
		// (set) Token: 0x06004EA3 RID: 20131 RVA: 0x0023871A File Offset: 0x0023691A
		[Description("离开某功能区后执行。")]
		[o_00__("1129")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(17.0)]
		[Category("全局事件")]
		[O0_O0O(true)]
		public EventString DeselectTab
		{
			get
			{
				return this.o00._0OO.;
			}
			set
			{
				this.o00._0OO. = value;
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06004EA4 RID: 20132 RVA: 0x00238723 File Offset: 0x00236923
		// (set) Token: 0x06004EA5 RID: 20133 RVA: 0x0023872B File Offset: 0x0023692B
		[o_00__("1130")]
		[o_oo_oOo__(0.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("系统空闲的时候执行。")]
		[Category("系统事件")]
		[O0_O0O(true)]
		public EventString SystemIdle
		{
			get
			{
				return this.O__.OO.;
			}
			set
			{
				this.O__.OO. = value;
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06004EA6 RID: 20134 RVA: 0x00238734 File Offset: 0x00236934
		// (set) Token: 0x06004EA7 RID: 20135 RVA: 0x0023873C File Offset: 0x0023693C
		[o_00__("1130")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("系统事件")]
		[Description("选择不同主表后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString MainTableChanged
		{
			get
			{
				return this.OO_0O.0____.;
			}
			set
			{
				this.OO_0O.0____. = value;
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06004EA8 RID: 20136 RVA: 0x00238745 File Offset: 0x00236945
		// (set) Token: 0x06004EA9 RID: 20137 RVA: 0x0023874D File Offset: 0x0023694D
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("选择不同表后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		public EventString CurrentTableChanged
		{
			get
			{
				return this.o__Oo_O.o0.;
			}
			set
			{
				this.o__Oo_O.o0. = value;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06004EAA RID: 20138 RVA: 0x00238756 File Offset: 0x00236956
		// (set) Token: 0x06004EAB RID: 20139 RVA: 0x0023875E File Offset: 0x0023695E
		[Description("选择不同行后执行。")]
		[Category("系统事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("1130")]
		[o_oo_oOo__(4.0)]
		public EventString CurrentChanged
		{
			get
			{
				return this.Oo0_o0_o.00oo.;
			}
			set
			{
				this.Oo0_o0_o.00oo. = value;
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06004EAC RID: 20140 RVA: 0x00238767 File Offset: 0x00236967
		// (set) Token: 0x06004EAD RID: 20141 RVA: 0x0023876F File Offset: 0x0023696F
		[Description("选择不同行位置后执行。")]
		[o_00__("1130")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("系统事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		public EventString PositionChanged
		{
			get
			{
				return this.O0OOO_.o_0Oo.;
			}
			set
			{
				this.O0OOO_.o_0Oo. = value;
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06004EAE RID: 20142 RVA: 0x00238778 File Offset: 0x00236978
		// (set) Token: 0x06004EAF RID: 20143 RVA: 0x00238780 File Offset: 0x00236980
		[o_00__("1130")]
		[Category("系统事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择不同的单元格后执行，也就是表的RowSel、ColSel属性发生变化后执行。")]
		[o_oo_oOo__(5.1)]
		[O0_O0O(true)]
		public EventString AfterSelChange
		{
			get
			{
				return this.Ooo.__0O00o.;
			}
			set
			{
				this.Ooo.__0O00o. = value;
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06004EB0 RID: 20144 RVA: 0x00238789 File Offset: 0x00236989
		// (set) Token: 0x06004EB1 RID: 20145 RVA: 0x00238791 File Offset: 0x00236991
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1130")]
		[Description("在表中选择不同区域后执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化后执行。")]
		[Category("系统事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(6.0)]
		public EventString AfterSelRangeChange
		{
			get
			{
				return this.O0oOOOoOO.O_o_.;
			}
			set
			{
				this.O0oOOOoOO.O_o_. = value;
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06004EB2 RID: 20146 RVA: 0x0023879A File Offset: 0x0023699A
		// (set) Token: 0x06004EB3 RID: 20147 RVA: 0x002387A2 File Offset: 0x002369A2
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("生成菜单后执行，通常用来做一些初始化工作。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(7.0)]
		public EventString Load
		{
			get
			{
				return this.Oo._o0O_o_0_0_.;
			}
			set
			{
				this.Oo._o0O_o_0_0_. = value;
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06004EB4 RID: 20148 RVA: 0x002387AB File Offset: 0x002369AB
		// (set) Token: 0x06004EB5 RID: 20149 RVA: 0x002387B3 File Offset: 0x002369B3
		[o_00__("1130")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("打开系统或者切换用户之后执行，可以在此针对用户进行权限方面的设置。")]
		[O0_O0O(true)]
		[Category("系统事件")]
		[o_oo_oOo__(8.0)]
		public EventString LoadUserSetting
		{
			get
			{
				return this.o0o00_.000.;
			}
			set
			{
				this.o0o00_.000. = value;
			}
		}

		// Token: 0x04002004 RID: 8196
		private VisualStyleEnum <<EMPTY_NAME>>;

		// Token: 0x04002005 RID: 8197
		private string <<EMPTY_NAME>>;

		// Token: 0x04002006 RID: 8198
		private string <<EMPTY_NAME>>;

		// Token: 0x04002007 RID: 8199
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002008 RID: 8200
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002009 RID: 8201
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400200A RID: 8202
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400200B RID: 8203
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400200C RID: 8204
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400200D RID: 8205
		internal RibbonQat <<EMPTY_NAME>>;

		// Token: 0x0400200E RID: 8206
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400200F RID: 8207
		internal RibbonConfigToolBar <<EMPTY_NAME>>;

		// Token: 0x04002010 RID: 8208
		internal RibbonTopToolBar <<EMPTY_NAME>>;

		// Token: 0x04002011 RID: 8209
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x04002012 RID: 8210
		internal RibbonBottomToolBar <<EMPTY_NAME>>;

		// Token: 0x04002013 RID: 8211
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x04002014 RID: 8212
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04002015 RID: 8213
		internal RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x04002016 RID: 8214
		internal ContextMenuCollection <<EMPTY_NAME>>;

		// Token: 0x04002017 RID: 8215
		internal RibbonTabCollection <<EMPTY_NAME>>;

		// Token: 0x04002018 RID: 8216
		internal RibbonTopTabCollection <<EMPTY_NAME>>;

		// Token: 0x04002019 RID: 8217
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400201A RID: 8218
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400201B RID: 8219
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400201C RID: 8220
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400201D RID: 8221
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400201E RID: 8222
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400201F RID: 8223
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002020 RID: 8224
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002021 RID: 8225
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002022 RID: 8226
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002023 RID: 8227
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002024 RID: 8228
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002025 RID: 8229
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002026 RID: 8230
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002027 RID: 8231
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002028 RID: 8232
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002029 RID: 8233
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400202A RID: 8234
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400202B RID: 8235
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400202C RID: 8236
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400202D RID: 8237
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400202E RID: 8238
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400202F RID: 8239
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002030 RID: 8240
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002031 RID: 8241
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002032 RID: 8242
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002033 RID: 8243
		private string <<EMPTY_NAME>>;
	}
}
