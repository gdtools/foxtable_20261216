using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200046C RID: 1132
	[O000o00("Ribbon")]
	internal class Ribbon
	{
		// Token: 0x06004BB8 RID: 19384 RVA: 0x00200E30 File Offset: 0x001FF030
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

		// Token: 0x06004BB9 RID: 19385 RVA: 0x00200EA0 File Offset: 0x001FF0A0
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

		// Token: 0x06004BBA RID: 19386 RVA: 0x0020122C File Offset: 0x001FF42C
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

		// Token: 0x06004BBB RID: 19387 RVA: 0x00201394 File Offset: 0x001FF594
		internal void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = o0oO0O0_0__.o0.oO_oo_o.();
			string str = "";
			string str2 = "";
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

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06004BBC RID: 19388 RVA: 0x002015BA File Offset: 0x001FF7BA
		internal DataTable DataTable
		{
			get
			{
				return this.oo.0_oO__o0o0.;
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06004BBD RID: 19389 RVA: 0x002015C2 File Offset: 0x001FF7C2
		// (set) Token: 0x06004BBE RID: 19390 RVA: 0x002015CA File Offset: 0x001FF7CA
		[DisplayName("标题")]
		[o_oo_oOo__(1.0)]
		[Category("属性")]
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

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06004BBF RID: 19391 RVA: 0x002015D3 File Offset: 0x001FF7D3
		// (set) Token: 0x06004BC0 RID: 19392 RVA: 0x002015DB File Offset: 0x001FF7DB
		[Category("属性")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("图标")]
		[o_oo_oOo__(3.0)]
		[Description("一个32*32尺寸的图标，或者对应大小的图片。")]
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

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06004BC1 RID: 19393 RVA: 0x002015E4 File Offset: 0x001FF7E4
		// (set) Token: 0x06004BC2 RID: 19394 RVA: 0x002015EC File Offset: 0x001FF7EC
		[Category("属性")]
		[o_oo_oOo__(3.1)]
		[DisplayName("允许最小化")]
		[DefaultValue(false)]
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

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06004BC3 RID: 19395 RVA: 0x002015F5 File Offset: 0x001FF7F5
		// (set) Token: 0x06004BC4 RID: 19396 RVA: 0x002015FD File Offset: 0x001FF7FD
		[o_oo_oOo__(3.11)]
		[DisplayName("默认最小化")]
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

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06004BC5 RID: 19397 RVA: 0x00201606 File Offset: 0x001FF806
		// (set) Token: 0x06004BC6 RID: 19398 RVA: 0x0020160E File Offset: 0x001FF80E
		[DisplayName("显示文件名")]
		[DefaultValue(true)]
		[o_oo_oOo__(3.2)]
		[Category("属性")]
		[Description("是否在标题栏显示当前打开文件的名称。")]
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

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06004BC7 RID: 19399 RVA: 0x00201617 File Offset: 0x001FF817
		// (set) Token: 0x06004BC8 RID: 19400 RVA: 0x0020161F File Offset: 0x001FF81F
		[DefaultValue(false)]
		[Category("属性")]
		[o_oo_oOo__(4.0)]
		[DisplayName("隐藏功能区标题")]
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

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06004BC9 RID: 19401 RVA: 0x00201628 File Offset: 0x001FF828
		// (set) Token: 0x06004BCA RID: 19402 RVA: 0x00201630 File Offset: 0x001FF830
		[Browsable(false)]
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

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06004BCB RID: 19403 RVA: 0x00201639 File Offset: 0x001FF839
		// (set) Token: 0x06004BCC RID: 19404 RVA: 0x00201641 File Offset: 0x001FF841
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
		[Description("单击某按钮后执行。")]
		[o_00__("1129")]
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

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06004BCD RID: 19405 RVA: 0x0020164A File Offset: 0x001FF84A
		// (set) Token: 0x06004BCE RID: 19406 RVA: 0x00201652 File Offset: 0x001FF852
		[Category("全局事件")]
		[Description("双击某按钮后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1129")]
		[Browsable(false)]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06004BCF RID: 19407 RVA: 0x0020165B File Offset: 0x001FF85B
		// (set) Token: 0x06004BD0 RID: 19408 RVA: 0x00201663 File Offset: 0x001FF863
		[Category("全局事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("某编辑框取消修改后执行。")]
		[o_00__("1129")]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06004BD1 RID: 19409 RVA: 0x0020166C File Offset: 0x001FF86C
		// (set) Token: 0x06004BD2 RID: 19410 RVA: 0x00201674 File Offset: 0x001FF874
		[Description("某编辑框提交修改后执行。")]
		[o_00__("1129")]
		[Category("全局事件")]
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

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06004BD3 RID: 19411 RVA: 0x0020167D File Offset: 0x001FF87D
		// (set) Token: 0x06004BD4 RID: 19412 RVA: 0x00201685 File Offset: 0x001FF885
		[o_00__("1129")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
		[Description("某编辑框内容改变后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06004BD5 RID: 19413 RVA: 0x0020168E File Offset: 0x001FF88E
		// (set) Token: 0x06004BD6 RID: 19414 RVA: 0x00201696 File Offset: 0x001FF896
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("某编辑框获得输入焦点后执行。")]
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

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x06004BD7 RID: 19415 RVA: 0x0020169F File Offset: 0x001FF89F
		// (set) Token: 0x06004BD8 RID: 19416 RVA: 0x002016A7 File Offset: 0x001FF8A7
		[o_00__("1129")]
		[Category("全局事件")]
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

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06004BD9 RID: 19417 RVA: 0x002016B0 File Offset: 0x001FF8B0
		// (set) Token: 0x06004BDA RID: 19418 RVA: 0x002016B8 File Offset: 0x001FF8B8
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("某检查框的选中状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(9.0)]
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

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06004BDB RID: 19419 RVA: 0x002016C1 File Offset: 0x001FF8C1
		// (set) Token: 0x06004BDC RID: 19420 RVA: 0x002016C9 File Offset: 0x001FF8C9
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("某状态按钮的状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06004BDD RID: 19421 RVA: 0x002016D2 File Offset: 0x001FF8D2
		// (set) Token: 0x06004BDE RID: 19422 RVA: 0x002016DA File Offset: 0x001FF8DA
		[o_00__("1129")]
		[Category("全局事件")]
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

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06004BDF RID: 19423 RVA: 0x002016E3 File Offset: 0x001FF8E3
		// (set) Token: 0x06004BE0 RID: 19424 RVA: 0x002016EB File Offset: 0x001FF8EB
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("在某组合框中选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06004BE1 RID: 19425 RVA: 0x002016F4 File Offset: 0x001FF8F4
		// (set) Token: 0x06004BE2 RID: 19426 RVA: 0x002016FC File Offset: 0x001FF8FC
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

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06004BE3 RID: 19427 RVA: 0x00201705 File Offset: 0x001FF905
		// (set) Token: 0x06004BE4 RID: 19428 RVA: 0x0020170D File Offset: 0x001FF90D
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("关闭下拉列表或菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06004BE5 RID: 19429 RVA: 0x00201716 File Offset: 0x001FF916
		// (set) Token: 0x06004BE6 RID: 19430 RVA: 0x0020171E File Offset: 0x001FF91E
		[Category("全局事件")]
		[o_00__("1129")]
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

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06004BE7 RID: 19431 RVA: 0x00201727 File Offset: 0x001FF927
		// (set) Token: 0x06004BE8 RID: 19432 RVA: 0x0020172F File Offset: 0x001FF92F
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

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06004BE9 RID: 19433 RVA: 0x00201738 File Offset: 0x001FF938
		// (set) Token: 0x06004BEA RID: 19434 RVA: 0x00201740 File Offset: 0x001FF940
		[o_00__("1129")]
		[Category("全局事件")]
		[Description("离开某功能区后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(17.0)]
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

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06004BEB RID: 19435 RVA: 0x00201749 File Offset: 0x001FF949
		// (set) Token: 0x06004BEC RID: 19436 RVA: 0x00201751 File Offset: 0x001FF951
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("系统空闲的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.0)]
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

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06004BED RID: 19437 RVA: 0x0020175A File Offset: 0x001FF95A
		// (set) Token: 0x06004BEE RID: 19438 RVA: 0x00201762 File Offset: 0x001FF962
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("选择不同主表后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06004BEF RID: 19439 RVA: 0x0020176B File Offset: 0x001FF96B
		// (set) Token: 0x06004BF0 RID: 19440 RVA: 0x00201773 File Offset: 0x001FF973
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

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06004BF1 RID: 19441 RVA: 0x0020177C File Offset: 0x001FF97C
		// (set) Token: 0x06004BF2 RID: 19442 RVA: 0x00201784 File Offset: 0x001FF984
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("选择不同行后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06004BF3 RID: 19443 RVA: 0x0020178D File Offset: 0x001FF98D
		// (set) Token: 0x06004BF4 RID: 19444 RVA: 0x00201795 File Offset: 0x001FF995
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("选择不同行位置后执行。")]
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

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06004BF5 RID: 19445 RVA: 0x0020179E File Offset: 0x001FF99E
		// (set) Token: 0x06004BF6 RID: 19446 RVA: 0x002017A6 File Offset: 0x001FF9A6
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("选择不同的单元格后执行，也就是表的RowSel、ColSel属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06004BF7 RID: 19447 RVA: 0x002017AF File Offset: 0x001FF9AF
		// (set) Token: 0x06004BF8 RID: 19448 RVA: 0x002017B7 File Offset: 0x001FF9B7
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("在表中选择不同区域后执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06004BF9 RID: 19449 RVA: 0x002017C0 File Offset: 0x001FF9C0
		// (set) Token: 0x06004BFA RID: 19450 RVA: 0x002017C8 File Offset: 0x001FF9C8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1130")]
		[Category("系统事件")]
		[Description("生成菜单后执行，通常用来做一些初始化工作。")]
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

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06004BFB RID: 19451 RVA: 0x002017D1 File Offset: 0x001FF9D1
		// (set) Token: 0x06004BFC RID: 19452 RVA: 0x002017D9 File Offset: 0x001FF9D9
		[Description("打开系统或者切换用户之后执行，可以在此针对用户进行权限方面的设置。")]
		[o_00__("1130")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04001F14 RID: 7956
		private VisualStyleEnum <<EMPTY_NAME>>;

		// Token: 0x04001F15 RID: 7957
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F16 RID: 7958
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F17 RID: 7959
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F18 RID: 7960
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F19 RID: 7961
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F1A RID: 7962
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F1B RID: 7963
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001F1C RID: 7964
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001F1D RID: 7965
		internal RibbonQat <<EMPTY_NAME>>;

		// Token: 0x04001F1E RID: 7966
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001F1F RID: 7967
		internal RibbonConfigToolBar <<EMPTY_NAME>>;

		// Token: 0x04001F20 RID: 7968
		internal RibbonTopToolBar <<EMPTY_NAME>>;

		// Token: 0x04001F21 RID: 7969
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x04001F22 RID: 7970
		internal RibbonBottomToolBar <<EMPTY_NAME>>;

		// Token: 0x04001F23 RID: 7971
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x04001F24 RID: 7972
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001F25 RID: 7973
		internal RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x04001F26 RID: 7974
		internal ContextMenuCollection <<EMPTY_NAME>>;

		// Token: 0x04001F27 RID: 7975
		internal RibbonTabCollection <<EMPTY_NAME>>;

		// Token: 0x04001F28 RID: 7976
		internal RibbonTopTabCollection <<EMPTY_NAME>>;

		// Token: 0x04001F29 RID: 7977
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001F2A RID: 7978
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F2B RID: 7979
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F2C RID: 7980
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F2D RID: 7981
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F2E RID: 7982
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F2F RID: 7983
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F30 RID: 7984
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F31 RID: 7985
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F32 RID: 7986
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F33 RID: 7987
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F34 RID: 7988
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F35 RID: 7989
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F36 RID: 7990
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F37 RID: 7991
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F38 RID: 7992
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F39 RID: 7993
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F3A RID: 7994
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F3B RID: 7995
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F3C RID: 7996
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F3D RID: 7997
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F3E RID: 7998
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F3F RID: 7999
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F40 RID: 8000
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F41 RID: 8001
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F42 RID: 8002
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F43 RID: 8003
		private string <<EMPTY_NAME>>;
	}
}
