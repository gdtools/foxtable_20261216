using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Neodynamic.WinControls.BarcodeProfessional;

namespace Foxtable.WinForm
{
	// Token: 0x02000501 RID: 1281
	[ComVisible(true)]
	public class BarCode : Control, O_OooOo0_
	{
		// Token: 0x06005270 RID: 21104 RVA: 0x0021CC07 File Offset: 0x0021AE07
		internal BarCode(O_00_0 A_0) : base(A_0, ControlTypeEnum.BarCode)
		{
			this.ooo0OOo_O_.O. = A_0;
		}

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06005271 RID: 21105 RVA: 0x0021CC19 File Offset: 0x0021AE19
		public Image Image
		{
			get
			{
				return Image.FromStream(new MemoryStream(this.ooo0OOo_O_.O..GetBarcodeImage(ImageFormat.Emf)));
			}
		}

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06005272 RID: 21106 RVA: 0x0021CC35 File Offset: 0x0021AE35
		// (set) Token: 0x06005273 RID: 21107 RVA: 0x0021CC42 File Offset: 0x0021AE42
		public double QuietZoneWidth
		{
			get
			{
				return this.ooo0OOo_O_.O..QuietZoneWidth;
			}
			set
			{
				this.ooo0OOo_O_.O..QuietZoneWidth = value;
			}
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06005274 RID: 21108 RVA: 0x0021CC50 File Offset: 0x0021AE50
		// (set) Token: 0x06005275 RID: 21109 RVA: 0x0021CD44 File Offset: 0x0021AF44
		public override string BindingField
		{
			get
			{
				if (this.ooo0OOo_O_.O..DataBindings.Count > 0)
				{
					try
					{
						foreach (object obj in this.ooo0OOo_O_.O..DataBindings)
						{
							Binding binding = (Binding)obj;
							if (Operators.CompareString(binding.PropertyName, "Code", true) == 0)
							{
								if (binding.DataSource is OOOoO__0_o0)
								{
									return ((OOOoO__0_o0)binding.DataSource).oo0O.oo_O0__O.() + "." + binding.BindingMemberInfo.BindingField;
								}
								if (binding.DataSource == OO_00oOO.Vars.VariableTable)
								{
									return "全局变量." + binding.BindingMemberInfo.BindingField;
								}
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				return null;
			}
			set
			{
				try
				{
					foreach (object obj in this.ooo0OOo_O_.O..DataBindings)
					{
						Binding binding = (Binding)obj;
						if (Operators.CompareString(binding.PropertyName, "Code", true) == 0)
						{
							this.ooo0OOo_O_.O..DataBindings.Remove(binding);
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (value.StartsWith("全局变量."))
					{
						string text = value.Substring(value.IndexOf('.') + 1);
						if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
						{
							this.ooo0OOo_O_.O..DataBindings.Add("Code", OO_00oOO.Vars.VariableTable, text).DataSourceUpdateMode = DataSourceUpdateMode.Never;
							return;
						}
					}
					else
					{
						Binding binding2 = OooOOoOOo.oooOoo.Oo.("Code", value);
						binding2.DataSourceUpdateMode = DataSourceUpdateMode.Never;
						if (binding2 != null)
						{
							this.ooo0OOo_O_.O..DataBindings.Add(binding2);
						}
					}
				}
			}
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06005276 RID: 21110 RVA: 0x0021CE80 File Offset: 0x0021B080
		// (set) Token: 0x06005277 RID: 21111 RVA: 0x0021CF74 File Offset: 0x0021B174
		public string BindingText
		{
			get
			{
				if (this.ooo0OOo_O_.O..DataBindings.Count > 0)
				{
					try
					{
						foreach (object obj in this.ooo0OOo_O_.O..DataBindings)
						{
							Binding binding = (Binding)obj;
							if (Operators.CompareString(binding.PropertyName, "Text", true) == 0)
							{
								if (binding.DataSource is OOOoO__0_o0)
								{
									return ((OOOoO__0_o0)binding.DataSource).oo0O.oo_O0__O.() + "." + binding.BindingMemberInfo.BindingField;
								}
								if (binding.DataSource == OO_00oOO.Vars.VariableTable)
								{
									return "全局变量." + binding.BindingMemberInfo.BindingField;
								}
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				return null;
			}
			set
			{
				try
				{
					foreach (object obj in this.ooo0OOo_O_.O..DataBindings)
					{
						Binding binding = (Binding)obj;
						if (Operators.CompareString(binding.PropertyName, "Text", true) == 0)
						{
							this.ooo0OOo_O_.O..DataBindings.Remove(binding);
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (value.StartsWith("全局变量."))
					{
						string text = value.Substring(value.IndexOf('.') + 1);
						if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
						{
							this.ooo0OOo_O_.O..DataBindings.Add("Text", OO_00oOO.Vars.VariableTable, text);
							return;
						}
					}
					else
					{
						Binding binding2 = OooOOoOOo.oooOoo.Oo.("Text", value);
						if (binding2 != null)
						{
							this.ooo0OOo_O_.O..DataBindings.Add(binding2);
						}
					}
				}
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06005278 RID: 21112 RVA: 0x0021D078 File Offset: 0x0021B278
		// (set) Token: 0x06005279 RID: 21113 RVA: 0x0021D16C File Offset: 0x0021B36C
		public string BindingHumanReadableText
		{
			get
			{
				if (this.ooo0OOo_O_.O..DataBindings.Count > 0)
				{
					try
					{
						foreach (object obj in this.ooo0OOo_O_.O..DataBindings)
						{
							Binding binding = (Binding)obj;
							if (Operators.CompareString(binding.PropertyName, "HumanReadableText", true) == 0)
							{
								if (binding.DataSource is OOOoO__0_o0)
								{
									return ((OOOoO__0_o0)binding.DataSource).oo0O.oo_O0__O.() + "." + binding.BindingMemberInfo.BindingField;
								}
								if (binding.DataSource == OO_00oOO.Vars.VariableTable)
								{
									return "全局变量." + binding.BindingMemberInfo.BindingField;
								}
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				return null;
			}
			set
			{
				try
				{
					foreach (object obj in this.ooo0OOo_O_.O..DataBindings)
					{
						Binding binding = (Binding)obj;
						if (Operators.CompareString(binding.PropertyName, "HumanReadableText", true) == 0)
						{
							this.ooo0OOo_O_.O..DataBindings.Remove(binding);
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (value.StartsWith("全局变量."))
					{
						string text = value.Substring(value.IndexOf('.') + 1);
						if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
						{
							this.ooo0OOo_O_.O..DataBindings.Add("HumanReadableText", OO_00oOO.Vars.VariableTable, text);
							return;
						}
					}
					else
					{
						Binding binding2 = OooOOoOOo.oooOoo.Oo.("HumanReadableText", value);
						if (binding2 != null)
						{
							this.ooo0OOo_O_.O..DataBindings.Add(binding2);
						}
					}
				}
			}
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x0600527A RID: 21114 RVA: 0x0021D270 File Offset: 0x0021B470
		// (set) Token: 0x0600527B RID: 21115 RVA: 0x0021D27D File Offset: 0x0021B47D
		public virtual string Code
		{
			get
			{
				return this.ooo0OOo_O_.O..Code;
			}
			set
			{
				this.ooo0OOo_O_.O..Code = value;
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600527C RID: 21116 RVA: 0x0021D28B File Offset: 0x0021B48B
		// (set) Token: 0x0600527D RID: 21117 RVA: 0x0021D298 File Offset: 0x0021B498
		public Symbology Symbology
		{
			get
			{
				return this.ooo0OOo_O_.O..Symbology;
			}
			set
			{
				this.ooo0OOo_O_.O..Symbology = value;
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600527E RID: 21118 RVA: 0x0021D2A6 File Offset: 0x0021B4A6
		// (set) Token: 0x0600527F RID: 21119 RVA: 0x0021D2B3 File Offset: 0x0021B4B3
		public double BarWidth
		{
			get
			{
				return this.ooo0OOo_O_.O..BarWidth;
			}
			set
			{
				this.ooo0OOo_O_.O..BarWidth = value;
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x06005280 RID: 21120 RVA: 0x0021D2C1 File Offset: 0x0021B4C1
		// (set) Token: 0x06005281 RID: 21121 RVA: 0x0021D2CE File Offset: 0x0021B4CE
		public double BarHeight
		{
			get
			{
				return this.ooo0OOo_O_.O..BarHeight;
			}
			set
			{
				this.ooo0OOo_O_.O..BarHeight = value;
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06005282 RID: 21122 RVA: 0x0021D2DC File Offset: 0x0021B4DC
		// (set) Token: 0x06005283 RID: 21123 RVA: 0x0021D2E9 File Offset: 0x0021B4E9
		public double BarRatio
		{
			get
			{
				return this.ooo0OOo_O_.O..BarRatio;
			}
			set
			{
				this.ooo0OOo_O_.O..BarRatio = value;
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06005284 RID: 21124 RVA: 0x0021D2F7 File Offset: 0x0021B4F7
		// (set) Token: 0x06005285 RID: 21125 RVA: 0x0021D304 File Offset: 0x0021B504
		public Rotate Rotate
		{
			get
			{
				return this.ooo0OOo_O_.O..Rotate;
			}
			set
			{
				this.ooo0OOo_O_.O..Rotate = value;
			}
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06005286 RID: 21126 RVA: 0x0021D312 File Offset: 0x0021B512
		// (set) Token: 0x06005287 RID: 21127 RVA: 0x0021D31F File Offset: 0x0021B51F
		public bool AddCheckSum
		{
			get
			{
				return this.ooo0OOo_O_.O..AddChecksum;
			}
			set
			{
				this.ooo0OOo_O_.O..AddChecksum = value;
			}
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06005288 RID: 21128 RVA: 0x0021D32D File Offset: 0x0021B52D
		// (set) Token: 0x06005289 RID: 21129 RVA: 0x0021D33A File Offset: 0x0021B53A
		public BearerBarStyle BearBarStyle
		{
			get
			{
				return this.ooo0OOo_O_.O..BearerBarStyle;
			}
			set
			{
				this.ooo0OOo_O_.O..BearerBarStyle = value;
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x0600528A RID: 21130 RVA: 0x0021D348 File Offset: 0x0021B548
		// (set) Token: 0x0600528B RID: 21131 RVA: 0x0021D355 File Offset: 0x0021B555
		public double BearerBarWidth
		{
			get
			{
				return this.ooo0OOo_O_.O..BearerBarWidth;
			}
			set
			{
				this.ooo0OOo_O_.O..BearerBarWidth = value;
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x0600528C RID: 21132 RVA: 0x0021D363 File Offset: 0x0021B563
		// (set) Token: 0x0600528D RID: 21133 RVA: 0x0021D370 File Offset: 0x0021B570
		public bool DisplayCode
		{
			get
			{
				return this.ooo0OOo_O_.O..DisplayCode;
			}
			set
			{
				this.ooo0OOo_O_.O..DisplayCode = value;
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600528E RID: 21134 RVA: 0x0021D37E File Offset: 0x0021B57E
		// (set) Token: 0x0600528F RID: 21135 RVA: 0x0021D38B File Offset: 0x0021B58B
		public bool DisplayChecksum
		{
			get
			{
				return this.ooo0OOo_O_.O..DisplayChecksum;
			}
			set
			{
				this.ooo0OOo_O_.O..DisplayChecksum = value;
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06005290 RID: 21136 RVA: 0x0021D399 File Offset: 0x0021B599
		// (set) Token: 0x06005291 RID: 21137 RVA: 0x0021D3A6 File Offset: 0x0021B5A6
		public virtual string HumanReadableText
		{
			get
			{
				return this.ooo0OOo_O_.O..HumanReadableText;
			}
			set
			{
				this.ooo0OOo_O_.O..HumanReadableText = value;
			}
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06005292 RID: 21138 RVA: 0x0021D3B4 File Offset: 0x0021B5B4
		// (set) Token: 0x06005293 RID: 21139 RVA: 0x0021D3C1 File Offset: 0x0021B5C1
		public bool DisplayStartStopChar
		{
			get
			{
				return this.ooo0OOo_O_.O..DisplayStartStopChar;
			}
			set
			{
				this.ooo0OOo_O_.O..DisplayStartStopChar = value;
			}
		}

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x06005294 RID: 21140 RVA: 0x0021D3CF File Offset: 0x0021B5CF
		// (set) Token: 0x06005295 RID: 21141 RVA: 0x0021D3DC File Offset: 0x0021B5DC
		public Alignment CodeAlignment
		{
			get
			{
				return this.ooo0OOo_O_.O..CodeAlignment;
			}
			set
			{
				this.ooo0OOo_O_.O..CodeAlignment = value;
			}
		}

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06005296 RID: 21142 RVA: 0x0021D3EA File Offset: 0x0021B5EA
		// (set) Token: 0x06005297 RID: 21143 RVA: 0x0021D3F7 File Offset: 0x0021B5F7
		public virtual string Text
		{
			get
			{
				return this.ooo0OOo_O_.O..Text;
			}
			set
			{
				this.ooo0OOo_O_.O..Text = value;
			}
		}

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06005298 RID: 21144 RVA: 0x0021D405 File Offset: 0x0021B605
		// (set) Token: 0x06005299 RID: 21145 RVA: 0x0021D412 File Offset: 0x0021B612
		public Alignment TextAlignment
		{
			get
			{
				return this.ooo0OOo_O_.O..TextAlignment;
			}
			set
			{
				this.ooo0OOo_O_.O..TextAlignment = value;
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x0600529A RID: 21146 RVA: 0x0021D420 File Offset: 0x0021B620
		// (set) Token: 0x0600529B RID: 21147 RVA: 0x0021D42D File Offset: 0x0021B62D
		public double TopMargin
		{
			get
			{
				return this.ooo0OOo_O_.O..TopMargin;
			}
			set
			{
				this.ooo0OOo_O_.O..TopMargin = value;
			}
		}

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x0600529C RID: 21148 RVA: 0x0021D43B File Offset: 0x0021B63B
		// (set) Token: 0x0600529D RID: 21149 RVA: 0x0021D448 File Offset: 0x0021B648
		public double BottomMargin
		{
			get
			{
				return this.ooo0OOo_O_.O..BottomMargin;
			}
			set
			{
				this.ooo0OOo_O_.O..BottomMargin = value;
			}
		}

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x0600529E RID: 21150 RVA: 0x0021D456 File Offset: 0x0021B656
		// (set) Token: 0x0600529F RID: 21151 RVA: 0x0021D463 File Offset: 0x0021B663
		public Font TextFont
		{
			get
			{
				return this.ooo0OOo_O_.O..TextFont;
			}
			set
			{
				this.ooo0OOo_O_.O..TextFont = (Font)value.Clone();
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x060052A0 RID: 21152 RVA: 0x0021D47B File Offset: 0x0021B67B
		// (set) Token: 0x060052A1 RID: 21153 RVA: 0x0021D488 File Offset: 0x0021B688
		public Color TextForeColor
		{
			get
			{
				return this.ooo0OOo_O_.O..TextForeColor;
			}
			set
			{
				this.ooo0OOo_O_.O..TextForeColor = value;
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x060052A2 RID: 21154 RVA: 0x0021D496 File Offset: 0x0021B696
		// (set) Token: 0x060052A3 RID: 21155 RVA: 0x0021D4A3 File Offset: 0x0021B6A3
		public AztecCodeFormat AztecCodeFormat
		{
			get
			{
				return this.ooo0OOo_O_.O..AztecCodeFormat;
			}
			set
			{
				this.ooo0OOo_O_.O..AztecCodeFormat = value;
			}
		}

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x060052A4 RID: 21156 RVA: 0x0021D4B1 File Offset: 0x0021B6B1
		// (set) Token: 0x060052A5 RID: 21157 RVA: 0x0021D4BE File Offset: 0x0021B6BE
		public double AztecCodeModuleSize
		{
			get
			{
				return this.ooo0OOo_O_.O..AztecCodeModuleSize;
			}
			set
			{
				this.ooo0OOo_O_.O..AztecCodeModuleSize = value;
			}
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x060052A6 RID: 21158 RVA: 0x0021D4CC File Offset: 0x0021B6CC
		// (set) Token: 0x060052A7 RID: 21159 RVA: 0x0021D4D9 File Offset: 0x0021B6D9
		public int AztecCodeErrorCorrection
		{
			get
			{
				return this.ooo0OOo_O_.O..AztecCodeErrorCorrection;
			}
			set
			{
				this.ooo0OOo_O_.O..AztecCodeErrorCorrection = value;
			}
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x060052A8 RID: 21160 RVA: 0x0021D4E7 File Offset: 0x0021B6E7
		// (set) Token: 0x060052A9 RID: 21161 RVA: 0x0021D4F4 File Offset: 0x0021B6F4
		public int AztecCodeRune
		{
			get
			{
				return this.ooo0OOo_O_.O..AztecCodeRune;
			}
			set
			{
				this.ooo0OOo_O_.O..AztecCodeRune = value;
			}
		}

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x060052AA RID: 21162 RVA: 0x0021D502 File Offset: 0x0021B702
		// (set) Token: 0x060052AB RID: 21163 RVA: 0x0021D50F File Offset: 0x0021B70F
		public CodabarStartStopChar CodabarStartChar
		{
			get
			{
				return this.ooo0OOo_O_.O..CodabarStartChar;
			}
			set
			{
				this.ooo0OOo_O_.O..CodabarStartChar = value;
			}
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x060052AC RID: 21164 RVA: 0x0021D51D File Offset: 0x0021B71D
		// (set) Token: 0x060052AD RID: 21165 RVA: 0x0021D52A File Offset: 0x0021B72A
		public CodabarStartStopChar CodabarStopChar
		{
			get
			{
				return this.ooo0OOo_O_.O..CodabarStopChar;
			}
			set
			{
				this.ooo0OOo_O_.O..CodabarStopChar = value;
			}
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x060052AE RID: 21166 RVA: 0x0021D538 File Offset: 0x0021B738
		// (set) Token: 0x060052AF RID: 21167 RVA: 0x0021D545 File Offset: 0x0021B745
		public Code128 Code128CharSet
		{
			get
			{
				return this.ooo0OOo_O_.O..Code128CharSet;
			}
			set
			{
				this.ooo0OOo_O_.O..Code128CharSet = value;
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x060052B0 RID: 21168 RVA: 0x0021D553 File Offset: 0x0021B753
		// (set) Token: 0x060052B1 RID: 21169 RVA: 0x0021D560 File Offset: 0x0021B760
		public Code16k Code16kMode
		{
			get
			{
				return this.ooo0OOo_O_.O..Code16kMode;
			}
			set
			{
				this.ooo0OOo_O_.O..Code16kMode = value;
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x060052B2 RID: 21170 RVA: 0x0021D56E File Offset: 0x0021B76E
		// (set) Token: 0x060052B3 RID: 21171 RVA: 0x0021D57B File Offset: 0x0021B77B
		public DataMatrixEncoding DataMatrixEncoding
		{
			get
			{
				return this.ooo0OOo_O_.O..DataMatrixEncoding;
			}
			set
			{
				this.ooo0OOo_O_.O..DataMatrixEncoding = value;
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x060052B4 RID: 21172 RVA: 0x0021D589 File Offset: 0x0021B789
		// (set) Token: 0x060052B5 RID: 21173 RVA: 0x0021D596 File Offset: 0x0021B796
		public DataMatrixFormat DataMatrixFormat
		{
			get
			{
				return this.ooo0OOo_O_.O..DataMatrixFormat;
			}
			set
			{
				this.ooo0OOo_O_.O..DataMatrixFormat = value;
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x060052B6 RID: 21174 RVA: 0x0021D5A4 File Offset: 0x0021B7A4
		// (set) Token: 0x060052B7 RID: 21175 RVA: 0x0021D5B1 File Offset: 0x0021B7B1
		public double DataMatrixModuleSize
		{
			get
			{
				return this.ooo0OOo_O_.O..DataMatrixModuleSize;
			}
			set
			{
				this.ooo0OOo_O_.O..DataMatrixModuleSize = value;
			}
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x060052B8 RID: 21176 RVA: 0x0021D5BF File Offset: 0x0021B7BF
		// (set) Token: 0x060052B9 RID: 21177 RVA: 0x0021D5CC File Offset: 0x0021B7CC
		public bool DataMatrixProcessTilde
		{
			get
			{
				return this.ooo0OOo_O_.O..DataMatrixProcessTilde;
			}
			set
			{
				this.ooo0OOo_O_.O..DataMatrixProcessTilde = value;
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x060052BA RID: 21178 RVA: 0x0021D5DA File Offset: 0x0021B7DA
		// (set) Token: 0x060052BB RID: 21179 RVA: 0x0021D5E7 File Offset: 0x0021B7E7
		public Supplement EanUpcSupplement
		{
			get
			{
				return this.ooo0OOo_O_.O..EanUpcSupplement;
			}
			set
			{
				this.ooo0OOo_O_.O..EanUpcSupplement = value;
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x060052BC RID: 21180 RVA: 0x0021D5F5 File Offset: 0x0021B7F5
		// (set) Token: 0x060052BD RID: 21181 RVA: 0x0021D602 File Offset: 0x0021B802
		public string EanUpcSupplementCode
		{
			get
			{
				return this.ooo0OOo_O_.O..EanUpcSupplementCode;
			}
			set
			{
				this.ooo0OOo_O_.O..EanUpcSupplementCode = value;
			}
		}

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x060052BE RID: 21182 RVA: 0x0021D610 File Offset: 0x0021B810
		// (set) Token: 0x060052BF RID: 21183 RVA: 0x0021D61D File Offset: 0x0021B81D
		public double EanUpcSupplementSeparation
		{
			get
			{
				return this.ooo0OOo_O_.O..EanUpcSupplementSeparation;
			}
			set
			{
				this.ooo0OOo_O_.O..EanUpcSupplementSeparation = value;
			}
		}

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060052C0 RID: 21184 RVA: 0x0021D62B File Offset: 0x0021B82B
		// (set) Token: 0x060052C1 RID: 21185 RVA: 0x0021D638 File Offset: 0x0021B838
		public double EanUpcSupplementTopMargin
		{
			get
			{
				return this.ooo0OOo_O_.O..EanUpcSupplementTopMargin;
			}
			set
			{
				this.ooo0OOo_O_.O..EanUpcSupplementTopMargin = value;
			}
		}

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060052C2 RID: 21186 RVA: 0x0021D646 File Offset: 0x0021B846
		// (set) Token: 0x060052C3 RID: 21187 RVA: 0x0021D653 File Offset: 0x0021B853
		public bool GuardBar
		{
			get
			{
				return this.ooo0OOo_O_.O..GuardBar;
			}
			set
			{
				this.ooo0OOo_O_.O..GuardBar = value;
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x060052C4 RID: 21188 RVA: 0x0021D661 File Offset: 0x0021B861
		// (set) Token: 0x060052C5 RID: 21189 RVA: 0x0021D66E File Offset: 0x0021B86E
		public double GuardBarHeight
		{
			get
			{
				return this.ooo0OOo_O_.O..GuardBarHeight;
			}
			set
			{
				this.ooo0OOo_O_.O..GuardBarHeight = value;
			}
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x060052C6 RID: 21190 RVA: 0x0021D67C File Offset: 0x0021B87C
		// (set) Token: 0x060052C7 RID: 21191 RVA: 0x0021D689 File Offset: 0x0021B889
		public UpcE UpcESystem
		{
			get
			{
				return this.ooo0OOo_O_.O..UpcESystem;
			}
			set
			{
				this.ooo0OOo_O_.O..UpcESystem = value;
			}
		}

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x060052C8 RID: 21192 RVA: 0x0021D697 File Offset: 0x0021B897
		// (set) Token: 0x060052C9 RID: 21193 RVA: 0x0021D6A4 File Offset: 0x0021B8A4
		public int SegmentsPerRow
		{
			get
			{
				return this.ooo0OOo_O_.O..SegmentsPerRow;
			}
			set
			{
				this.ooo0OOo_O_.O..SegmentsPerRow = value;
			}
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x060052CA RID: 21194 RVA: 0x0021D6B2 File Offset: 0x0021B8B2
		// (set) Token: 0x060052CB RID: 21195 RVA: 0x0021D6BF File Offset: 0x0021B8BF
		public bool HibcFormatHumanReadableText
		{
			get
			{
				return this.ooo0OOo_O_.O..HibcFormatHumanReadableText;
			}
			set
			{
				this.ooo0OOo_O_.O..HibcFormatHumanReadableText = value;
			}
		}

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x060052CC RID: 21196 RVA: 0x0021D6CD File Offset: 0x0021B8CD
		// (set) Token: 0x060052CD RID: 21197 RVA: 0x0021D6DA File Offset: 0x0021B8DA
		public Isbt128DataStructure Isbt128DataStructure
		{
			get
			{
				return this.ooo0OOo_O_.O..Isbt128DataStructure;
			}
			set
			{
				this.ooo0OOo_O_.O..Isbt128DataStructure = value;
			}
		}

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x060052CE RID: 21198 RVA: 0x0021D6E8 File Offset: 0x0021B8E8
		// (set) Token: 0x060052CF RID: 21199 RVA: 0x0021D6F5 File Offset: 0x0021B8F5
		public MaxiCodeModes MaxiCodeMode
		{
			get
			{
				return this.ooo0OOo_O_.O..MaxiCodeMode;
			}
			set
			{
				this.ooo0OOo_O_.O..MaxiCodeMode = value;
			}
		}

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x060052D0 RID: 21200 RVA: 0x0021D703 File Offset: 0x0021B903
		// (set) Token: 0x060052D1 RID: 21201 RVA: 0x0021D710 File Offset: 0x0021B910
		public bool MaxiCodeProcessTilde
		{
			get
			{
				return this.ooo0OOo_O_.O..MaxiCodeProcessTilde;
			}
			set
			{
				this.ooo0OOo_O_.O..MaxiCodeProcessTilde = value;
			}
		}

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x060052D2 RID: 21202 RVA: 0x0021D71E File Offset: 0x0021B91E
		// (set) Token: 0x060052D3 RID: 21203 RVA: 0x0021D72B File Offset: 0x0021B92B
		public int MaxiCodeSymbolCount
		{
			get
			{
				return this.ooo0OOo_O_.O..MaxiCodeSymbolCount;
			}
			set
			{
				this.ooo0OOo_O_.O..MaxiCodeSymbolCount = value;
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x060052D4 RID: 21204 RVA: 0x0021D739 File Offset: 0x0021B939
		// (set) Token: 0x060052D5 RID: 21205 RVA: 0x0021D746 File Offset: 0x0021B946
		public int MaxiCodeSymbolIndex
		{
			get
			{
				return this.ooo0OOo_O_.O..MaxiCodeSymbolIndex;
			}
			set
			{
				this.ooo0OOo_O_.O..MaxiCodeSymbolIndex = value;
			}
		}

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x060052D6 RID: 21206 RVA: 0x0021D754 File Offset: 0x0021B954
		// (set) Token: 0x060052D7 RID: 21207 RVA: 0x0021D761 File Offset: 0x0021B961
		public MsiChecksum ms
		{
			get
			{
				return this.ooo0OOo_O_.O..MsiChecksum;
			}
			set
			{
				this.ooo0OOo_O_.O..MsiChecksum = value;
			}
		}

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x060052D8 RID: 21208 RVA: 0x0021D76F File Offset: 0x0021B96F
		// (set) Token: 0x060052D9 RID: 21209 RVA: 0x0021D77C File Offset: 0x0021B97C
		public MicroPdf417Version MicroPdf417Version
		{
			get
			{
				return this.ooo0OOo_O_.O..MicroPdf417Version;
			}
			set
			{
				this.ooo0OOo_O_.O..MicroPdf417Version = value;
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x060052DA RID: 21210 RVA: 0x0021D78A File Offset: 0x0021B98A
		// (set) Token: 0x060052DB RID: 21211 RVA: 0x0021D797 File Offset: 0x0021B997
		public double Pdf417AspectRatio
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417AspectRatio;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417AspectRatio = value;
			}
		}

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x060052DC RID: 21212 RVA: 0x0021D7A5 File Offset: 0x0021B9A5
		// (set) Token: 0x060052DD RID: 21213 RVA: 0x0021D7B2 File Offset: 0x0021B9B2
		public int Pdf417Columns
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417Columns;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417Columns = value;
			}
		}

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x060052DE RID: 21214 RVA: 0x0021D7C0 File Offset: 0x0021B9C0
		// (set) Token: 0x060052DF RID: 21215 RVA: 0x0021D7CD File Offset: 0x0021B9CD
		public Pdf417CompactionType Pdf417CompactionType
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417CompactionType;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417CompactionType = value;
			}
		}

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060052E0 RID: 21216 RVA: 0x0021D7DB File Offset: 0x0021B9DB
		// (set) Token: 0x060052E1 RID: 21217 RVA: 0x0021D7E8 File Offset: 0x0021B9E8
		public Pdf417ErrorCorrection Pdf417ErrorCorrectionLevel
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417ErrorCorrectionLevel;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417ErrorCorrectionLevel = value;
			}
		}

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060052E2 RID: 21218 RVA: 0x0021D7F6 File Offset: 0x0021B9F6
		// (set) Token: 0x060052E3 RID: 21219 RVA: 0x0021D803 File Offset: 0x0021BA03
		public string Pdf417FileId
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417FileId;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417FileId = value;
			}
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x060052E4 RID: 21220 RVA: 0x0021D811 File Offset: 0x0021BA11
		// (set) Token: 0x060052E5 RID: 21221 RVA: 0x0021D81E File Offset: 0x0021BA1E
		public int Pdf417Rows
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417Rows;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417Rows = value;
			}
		}

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x060052E6 RID: 21222 RVA: 0x0021D82C File Offset: 0x0021BA2C
		// (set) Token: 0x060052E7 RID: 21223 RVA: 0x0021D839 File Offset: 0x0021BA39
		public int Pdf417SegmentCount
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417SegmentCount;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417SegmentCount = value;
			}
		}

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x060052E8 RID: 21224 RVA: 0x0021D847 File Offset: 0x0021BA47
		// (set) Token: 0x060052E9 RID: 21225 RVA: 0x0021D854 File Offset: 0x0021BA54
		public int Pdf417SegmentIndex
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417SegmentIndex;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417SegmentIndex = value;
			}
		}

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x060052EA RID: 21226 RVA: 0x0021D862 File Offset: 0x0021BA62
		// (set) Token: 0x060052EB RID: 21227 RVA: 0x0021D86F File Offset: 0x0021BA6F
		public bool Pdf417Truncated
		{
			get
			{
				return this.ooo0OOo_O_.O..Pdf417Truncated;
			}
			set
			{
				this.ooo0OOo_O_.O..Pdf417Truncated = value;
			}
		}

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x060052EC RID: 21228 RVA: 0x0021D87D File Offset: 0x0021BA7D
		// (set) Token: 0x060052ED RID: 21229 RVA: 0x0021D88A File Offset: 0x0021BA8A
		public double PharmacodeBarsSpacing
		{
			get
			{
				return this.ooo0OOo_O_.O..PharmacodeBarsSpacing;
			}
			set
			{
				this.ooo0OOo_O_.O..PharmacodeBarsSpacing = value;
			}
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x060052EE RID: 21230 RVA: 0x0021D898 File Offset: 0x0021BA98
		// (set) Token: 0x060052EF RID: 21231 RVA: 0x0021D8A5 File Offset: 0x0021BAA5
		public double PharmacodeThickBarWidth
		{
			get
			{
				return this.ooo0OOo_O_.O..PharmacodeThickBarWidth;
			}
			set
			{
				this.ooo0OOo_O_.O..PharmacodeThickBarWidth = value;
			}
		}

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x060052F0 RID: 21232 RVA: 0x0021D8B3 File Offset: 0x0021BAB3
		// (set) Token: 0x060052F1 RID: 21233 RVA: 0x0021D8C0 File Offset: 0x0021BAC0
		public double PharmacodeThinBarWidth
		{
			get
			{
				return this.ooo0OOo_O_.O..PharmacodeThinBarWidth;
			}
			set
			{
				this.ooo0OOo_O_.O..PharmacodeThinBarWidth = value;
			}
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x060052F2 RID: 21234 RVA: 0x0021D8CE File Offset: 0x0021BACE
		// (set) Token: 0x060052F3 RID: 21235 RVA: 0x0021D8DB File Offset: 0x0021BADB
		public double PlanetHeightShortBar
		{
			get
			{
				return this.ooo0OOo_O_.O..PlanetHeightShortBar;
			}
			set
			{
				this.ooo0OOo_O_.O..PlanetHeightShortBar = value;
			}
		}

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x060052F4 RID: 21236 RVA: 0x0021D8E9 File Offset: 0x0021BAE9
		// (set) Token: 0x060052F5 RID: 21237 RVA: 0x0021D8F6 File Offset: 0x0021BAF6
		public double PlanetHeightTallBar
		{
			get
			{
				return this.ooo0OOo_O_.O..PlanetHeightTallBar;
			}
			set
			{
				this.ooo0OOo_O_.O..PlanetHeightTallBar = value;
			}
		}

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x060052F6 RID: 21238 RVA: 0x0021D904 File Offset: 0x0021BB04
		// (set) Token: 0x060052F7 RID: 21239 RVA: 0x0021D911 File Offset: 0x0021BB11
		public bool Postal4StateAddStartStopChar
		{
			get
			{
				return this.ooo0OOo_O_.O..Postal4StateAddStartStopChar;
			}
			set
			{
				this.ooo0OOo_O_.O..Postal4StateAddStartStopChar = value;
			}
		}

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060052F8 RID: 21240 RVA: 0x0021D91F File Offset: 0x0021BB1F
		// (set) Token: 0x060052F9 RID: 21241 RVA: 0x0021D92C File Offset: 0x0021BB2C
		public double Postal4StateBarsSpacing
		{
			get
			{
				return this.ooo0OOo_O_.O..Postal4StateBarsSpacing;
			}
			set
			{
				this.ooo0OOo_O_.O..Postal4StateBarsSpacing = value;
			}
		}

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060052FA RID: 21242 RVA: 0x0021D93A File Offset: 0x0021BB3A
		// (set) Token: 0x060052FB RID: 21243 RVA: 0x0021D947 File Offset: 0x0021BB47
		public double Postal4StateTrackerBarHeight
		{
			get
			{
				return this.ooo0OOo_O_.O..Postal4StateTrackerBarHeight;
			}
			set
			{
				this.ooo0OOo_O_.O..Postal4StateTrackerBarHeight = value;
			}
		}

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060052FC RID: 21244 RVA: 0x0021D955 File Offset: 0x0021BB55
		// (set) Token: 0x060052FD RID: 21245 RVA: 0x0021D962 File Offset: 0x0021BB62
		public double Postal4StateTrackerBarWidth
		{
			get
			{
				return this.ooo0OOo_O_.O..Postal4StateTrackerBarWidth;
			}
			set
			{
				this.ooo0OOo_O_.O..Postal4StateTrackerBarWidth = value;
			}
		}

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060052FE RID: 21246 RVA: 0x0021D970 File Offset: 0x0021BB70
		// (set) Token: 0x060052FF RID: 21247 RVA: 0x0021D97D File Offset: 0x0021BB7D
		public double PostnetHeightShortBar
		{
			get
			{
				return this.ooo0OOo_O_.O..PostnetHeightShortBar;
			}
			set
			{
				this.ooo0OOo_O_.O..PostnetHeightShortBar = value;
			}
		}

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x06005300 RID: 21248 RVA: 0x0021D98B File Offset: 0x0021BB8B
		// (set) Token: 0x06005301 RID: 21249 RVA: 0x0021D998 File Offset: 0x0021BB98
		public double PostnetHeightTallBar
		{
			get
			{
				return this.ooo0OOo_O_.O..PostnetHeightTallBar;
			}
			set
			{
				this.ooo0OOo_O_.O..PostnetHeightTallBar = value;
			}
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x06005302 RID: 21250 RVA: 0x0021D9A6 File Offset: 0x0021BBA6
		// (set) Token: 0x06005303 RID: 21251 RVA: 0x0021D9B3 File Offset: 0x0021BBB3
		public MicroQRCodeVersion MicroQRCodeVersion
		{
			get
			{
				return this.ooo0OOo_O_.O..MicroQRCodeVersion;
			}
			set
			{
				this.ooo0OOo_O_.O..MicroQRCodeVersion = value;
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06005304 RID: 21252 RVA: 0x0021D9C1 File Offset: 0x0021BBC1
		// (set) Token: 0x06005305 RID: 21253 RVA: 0x0021D9CE File Offset: 0x0021BBCE
		public QRCodeEncoding QRCodeEncoding
		{
			get
			{
				return this.ooo0OOo_O_.O..QRCodeEncoding;
			}
			set
			{
				this.ooo0OOo_O_.O..QRCodeEncoding = value;
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06005306 RID: 21254 RVA: 0x0021D9DC File Offset: 0x0021BBDC
		// (set) Token: 0x06005307 RID: 21255 RVA: 0x0021D9E9 File Offset: 0x0021BBE9
		public QRCodeVersion QRCodeVersion
		{
			get
			{
				return this.ooo0OOo_O_.O..QRCodeVersion;
			}
			set
			{
				this.ooo0OOo_O_.O..QRCodeVersion = value;
			}
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06005308 RID: 21256 RVA: 0x0021D9F7 File Offset: 0x0021BBF7
		// (set) Token: 0x06005309 RID: 21257 RVA: 0x0021DA04 File Offset: 0x0021BC04
		public QRCodeErrorCorrectionLevel QRCodeErrorCorrectionLevel
		{
			get
			{
				return this.ooo0OOo_O_.O..QRCodeErrorCorrectionLevel;
			}
			set
			{
				this.ooo0OOo_O_.O..QRCodeErrorCorrectionLevel = value;
			}
		}

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x0021DA12 File Offset: 0x0021BC12
		// (set) Token: 0x0600530B RID: 21259 RVA: 0x0021DA1F File Offset: 0x0021BC1F
		public string QRCodeByteEncodingName
		{
			get
			{
				return this.ooo0OOo_O_.O..QRCodeByteEncodingName;
			}
			set
			{
				this.ooo0OOo_O_.O..QRCodeByteEncodingName = value;
			}
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x0600530C RID: 21260 RVA: 0x0021DA2D File Offset: 0x0021BC2D
		// (set) Token: 0x0600530D RID: 21261 RVA: 0x0021DA3A File Offset: 0x0021BC3A
		public double QRCodeModuleSize
		{
			get
			{
				return this.ooo0OOo_O_.O..QRCodeModuleSize;
			}
			set
			{
				this.ooo0OOo_O_.O..QRCodeModuleSize = value;
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x0021DA48 File Offset: 0x0021BC48
		// (set) Token: 0x0600530F RID: 21263 RVA: 0x0021DA55 File Offset: 0x0021BC55
		public TelepenEncoding TelepenEncoding
		{
			get
			{
				return this.ooo0OOo_O_.O..TelepenEncoding;
			}
			set
			{
				this.ooo0OOo_O_.O..TelepenEncoding = value;
			}
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x06005310 RID: 21264 RVA: 0x0021DA63 File Offset: 0x0021BC63
		// (set) Token: 0x06005311 RID: 21265 RVA: 0x0021DA70 File Offset: 0x0021BC70
		public FIM UspsFimPattern
		{
			get
			{
				return this.ooo0OOo_O_.O..UspsFimPattern;
			}
			set
			{
				this.ooo0OOo_O_.O..UspsFimPattern = value;
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x06005312 RID: 21266 RVA: 0x0021DA7E File Offset: 0x0021BC7E
		// (set) Token: 0x06005313 RID: 21267 RVA: 0x0021DA8B File Offset: 0x0021BC8B
		public int UspsHorizontalBarsCount
		{
			get
			{
				return this.ooo0OOo_O_.O..UspsHorizontalBarsCount;
			}
			set
			{
				this.ooo0OOo_O_.O..UspsHorizontalBarsCount = value;
			}
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x0021DA99 File Offset: 0x0021BC99
		public void SaveImage(string FileName)
		{
			this.SaveImage(FileName, 300f);
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x0021DAA8 File Offset: 0x0021BCA8
		public void SaveImage(string FileName, float dpi)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			this.ooo0OOo_O_.O..Save(FileName, O00O0_oo_.O_._0o_Oo0.(FileName), dpi);
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x0021DAEC File Offset: 0x0021BCEC
		public Image GetImage()
		{
			return this.ooo0OOo_O_.O..GetBarcodeImage(300f);
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x0021DAFE File Offset: 0x0021BCFE
		public Image GetImage(int dpi)
		{
			return this.ooo0OOo_O_.O..GetBarcodeImage((float)dpi);
		}

		// Token: 0x06005318 RID: 21272 RVA: 0x0021DB0D File Offset: 0x0021BD0D
		public void CopyImage()
		{
			Clipboard.SetImage(this.ooo0OOo_O_.O..GetBarcodeImage(300f));
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x0021DB24 File Offset: 0x0021BD24
		public void CopyImage(int dpi)
		{
			Clipboard.SetImage(this.ooo0OOo_O_.O..GetBarcodeImage((float)dpi));
		}

		// Token: 0x0600531A RID: 21274 RVA: 0x0021DB38 File Offset: 0x0021BD38
		public void DrawOnCanvas(Graphics graphic)
		{
			this.ooo0OOo_O_.O..DrawOnCanvas(graphic);
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x0021DB46 File Offset: 0x0021BD46
		public void DrawOnCanvas(Graphics graphic, float x, float y)
		{
			this.ooo0OOo_O_.O..DrawOnCanvas(graphic, new PointF(x, y));
		}

		// Token: 0x0600531C RID: 21276 RVA: 0x0021DB5B File Offset: 0x0021BD5B
		public void DrawOnCanvas(Graphics graphic, float x, float y, float Scale)
		{
			this.ooo0OOo_O_.O..DrawOnCanvas(graphic, new PointF(x, y), Scale);
		}

		// Token: 0x0600531D RID: 21277 RVA: 0x0021DB72 File Offset: 0x0021BD72
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021D1 RID: 8657
		private O_00_0 <<EMPTY_NAME>>;
	}
}
