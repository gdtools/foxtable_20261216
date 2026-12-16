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
	// Token: 0x02000514 RID: 1300
	[ComVisible(true)]
	public class BarCode : Control, O_OooOo0_
	{
		// Token: 0x0600555A RID: 21850 RVA: 0x00259ABF File Offset: 0x00257CBF
		internal BarCode(O_00_0 A_0) : base(A_0, ControlTypeEnum.BarCode)
		{
			this.ooo0OOo_O_.O. = A_0;
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x0600555B RID: 21851 RVA: 0x00259AD1 File Offset: 0x00257CD1
		public Image Image
		{
			get
			{
				return Image.FromStream(new MemoryStream(this.ooo0OOo_O_.O..GetBarcodeImage(ImageFormat.Emf)));
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600555C RID: 21852 RVA: 0x00259AED File Offset: 0x00257CED
		// (set) Token: 0x0600555D RID: 21853 RVA: 0x00259AFA File Offset: 0x00257CFA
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

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600555E RID: 21854 RVA: 0x00259B08 File Offset: 0x00257D08
		// (set) Token: 0x0600555F RID: 21855 RVA: 0x00259BFC File Offset: 0x00257DFC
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

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x06005560 RID: 21856 RVA: 0x00259D38 File Offset: 0x00257F38
		// (set) Token: 0x06005561 RID: 21857 RVA: 0x00259E2C File Offset: 0x0025802C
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

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06005562 RID: 21858 RVA: 0x00259F30 File Offset: 0x00258130
		// (set) Token: 0x06005563 RID: 21859 RVA: 0x0025A024 File Offset: 0x00258224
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

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06005564 RID: 21860 RVA: 0x0025A128 File Offset: 0x00258328
		// (set) Token: 0x06005565 RID: 21861 RVA: 0x0025A135 File Offset: 0x00258335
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

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06005566 RID: 21862 RVA: 0x0025A143 File Offset: 0x00258343
		// (set) Token: 0x06005567 RID: 21863 RVA: 0x0025A150 File Offset: 0x00258350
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

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06005568 RID: 21864 RVA: 0x0025A15E File Offset: 0x0025835E
		// (set) Token: 0x06005569 RID: 21865 RVA: 0x0025A16B File Offset: 0x0025836B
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

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x0600556A RID: 21866 RVA: 0x0025A179 File Offset: 0x00258379
		// (set) Token: 0x0600556B RID: 21867 RVA: 0x0025A186 File Offset: 0x00258386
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

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x0600556C RID: 21868 RVA: 0x0025A194 File Offset: 0x00258394
		// (set) Token: 0x0600556D RID: 21869 RVA: 0x0025A1A1 File Offset: 0x002583A1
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

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600556E RID: 21870 RVA: 0x0025A1AF File Offset: 0x002583AF
		// (set) Token: 0x0600556F RID: 21871 RVA: 0x0025A1BC File Offset: 0x002583BC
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

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06005570 RID: 21872 RVA: 0x0025A1CA File Offset: 0x002583CA
		// (set) Token: 0x06005571 RID: 21873 RVA: 0x0025A1D7 File Offset: 0x002583D7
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

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06005572 RID: 21874 RVA: 0x0025A1E5 File Offset: 0x002583E5
		// (set) Token: 0x06005573 RID: 21875 RVA: 0x0025A1F2 File Offset: 0x002583F2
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

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x06005574 RID: 21876 RVA: 0x0025A200 File Offset: 0x00258400
		// (set) Token: 0x06005575 RID: 21877 RVA: 0x0025A20D File Offset: 0x0025840D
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

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06005576 RID: 21878 RVA: 0x0025A21B File Offset: 0x0025841B
		// (set) Token: 0x06005577 RID: 21879 RVA: 0x0025A228 File Offset: 0x00258428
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

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06005578 RID: 21880 RVA: 0x0025A236 File Offset: 0x00258436
		// (set) Token: 0x06005579 RID: 21881 RVA: 0x0025A243 File Offset: 0x00258443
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

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x0600557A RID: 21882 RVA: 0x0025A251 File Offset: 0x00258451
		// (set) Token: 0x0600557B RID: 21883 RVA: 0x0025A25E File Offset: 0x0025845E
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

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x0600557C RID: 21884 RVA: 0x0025A26C File Offset: 0x0025846C
		// (set) Token: 0x0600557D RID: 21885 RVA: 0x0025A279 File Offset: 0x00258479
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

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x0600557E RID: 21886 RVA: 0x0025A287 File Offset: 0x00258487
		// (set) Token: 0x0600557F RID: 21887 RVA: 0x0025A294 File Offset: 0x00258494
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

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x06005580 RID: 21888 RVA: 0x0025A2A2 File Offset: 0x002584A2
		// (set) Token: 0x06005581 RID: 21889 RVA: 0x0025A2AF File Offset: 0x002584AF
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

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x06005582 RID: 21890 RVA: 0x0025A2BD File Offset: 0x002584BD
		// (set) Token: 0x06005583 RID: 21891 RVA: 0x0025A2CA File Offset: 0x002584CA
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

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x06005584 RID: 21892 RVA: 0x0025A2D8 File Offset: 0x002584D8
		// (set) Token: 0x06005585 RID: 21893 RVA: 0x0025A2E5 File Offset: 0x002584E5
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

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x06005586 RID: 21894 RVA: 0x0025A2F3 File Offset: 0x002584F3
		// (set) Token: 0x06005587 RID: 21895 RVA: 0x0025A300 File Offset: 0x00258500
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

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x06005588 RID: 21896 RVA: 0x0025A30E File Offset: 0x0025850E
		// (set) Token: 0x06005589 RID: 21897 RVA: 0x0025A31B File Offset: 0x0025851B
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

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x0600558A RID: 21898 RVA: 0x0025A333 File Offset: 0x00258533
		// (set) Token: 0x0600558B RID: 21899 RVA: 0x0025A340 File Offset: 0x00258540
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

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x0600558C RID: 21900 RVA: 0x0025A34E File Offset: 0x0025854E
		// (set) Token: 0x0600558D RID: 21901 RVA: 0x0025A35B File Offset: 0x0025855B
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

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x0600558E RID: 21902 RVA: 0x0025A369 File Offset: 0x00258569
		// (set) Token: 0x0600558F RID: 21903 RVA: 0x0025A376 File Offset: 0x00258576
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

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06005590 RID: 21904 RVA: 0x0025A384 File Offset: 0x00258584
		// (set) Token: 0x06005591 RID: 21905 RVA: 0x0025A391 File Offset: 0x00258591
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

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06005592 RID: 21906 RVA: 0x0025A39F File Offset: 0x0025859F
		// (set) Token: 0x06005593 RID: 21907 RVA: 0x0025A3AC File Offset: 0x002585AC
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

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x06005594 RID: 21908 RVA: 0x0025A3BA File Offset: 0x002585BA
		// (set) Token: 0x06005595 RID: 21909 RVA: 0x0025A3C7 File Offset: 0x002585C7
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

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x06005596 RID: 21910 RVA: 0x0025A3D5 File Offset: 0x002585D5
		// (set) Token: 0x06005597 RID: 21911 RVA: 0x0025A3E2 File Offset: 0x002585E2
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

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06005598 RID: 21912 RVA: 0x0025A3F0 File Offset: 0x002585F0
		// (set) Token: 0x06005599 RID: 21913 RVA: 0x0025A3FD File Offset: 0x002585FD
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

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x0600559A RID: 21914 RVA: 0x0025A40B File Offset: 0x0025860B
		// (set) Token: 0x0600559B RID: 21915 RVA: 0x0025A418 File Offset: 0x00258618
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

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x0600559C RID: 21916 RVA: 0x0025A426 File Offset: 0x00258626
		// (set) Token: 0x0600559D RID: 21917 RVA: 0x0025A433 File Offset: 0x00258633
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

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x0600559E RID: 21918 RVA: 0x0025A441 File Offset: 0x00258641
		// (set) Token: 0x0600559F RID: 21919 RVA: 0x0025A44E File Offset: 0x0025864E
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

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060055A0 RID: 21920 RVA: 0x0025A45C File Offset: 0x0025865C
		// (set) Token: 0x060055A1 RID: 21921 RVA: 0x0025A469 File Offset: 0x00258669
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

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060055A2 RID: 21922 RVA: 0x0025A477 File Offset: 0x00258677
		// (set) Token: 0x060055A3 RID: 21923 RVA: 0x0025A484 File Offset: 0x00258684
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

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x060055A4 RID: 21924 RVA: 0x0025A492 File Offset: 0x00258692
		// (set) Token: 0x060055A5 RID: 21925 RVA: 0x0025A49F File Offset: 0x0025869F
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

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x060055A6 RID: 21926 RVA: 0x0025A4AD File Offset: 0x002586AD
		// (set) Token: 0x060055A7 RID: 21927 RVA: 0x0025A4BA File Offset: 0x002586BA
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

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x060055A8 RID: 21928 RVA: 0x0025A4C8 File Offset: 0x002586C8
		// (set) Token: 0x060055A9 RID: 21929 RVA: 0x0025A4D5 File Offset: 0x002586D5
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

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x060055AA RID: 21930 RVA: 0x0025A4E3 File Offset: 0x002586E3
		// (set) Token: 0x060055AB RID: 21931 RVA: 0x0025A4F0 File Offset: 0x002586F0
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

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x060055AC RID: 21932 RVA: 0x0025A4FE File Offset: 0x002586FE
		// (set) Token: 0x060055AD RID: 21933 RVA: 0x0025A50B File Offset: 0x0025870B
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

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x060055AE RID: 21934 RVA: 0x0025A519 File Offset: 0x00258719
		// (set) Token: 0x060055AF RID: 21935 RVA: 0x0025A526 File Offset: 0x00258726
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

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x060055B0 RID: 21936 RVA: 0x0025A534 File Offset: 0x00258734
		// (set) Token: 0x060055B1 RID: 21937 RVA: 0x0025A541 File Offset: 0x00258741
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

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x060055B2 RID: 21938 RVA: 0x0025A54F File Offset: 0x0025874F
		// (set) Token: 0x060055B3 RID: 21939 RVA: 0x0025A55C File Offset: 0x0025875C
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

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x060055B4 RID: 21940 RVA: 0x0025A56A File Offset: 0x0025876A
		// (set) Token: 0x060055B5 RID: 21941 RVA: 0x0025A577 File Offset: 0x00258777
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

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x060055B6 RID: 21942 RVA: 0x0025A585 File Offset: 0x00258785
		// (set) Token: 0x060055B7 RID: 21943 RVA: 0x0025A592 File Offset: 0x00258792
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

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x060055B8 RID: 21944 RVA: 0x0025A5A0 File Offset: 0x002587A0
		// (set) Token: 0x060055B9 RID: 21945 RVA: 0x0025A5AD File Offset: 0x002587AD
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

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x060055BA RID: 21946 RVA: 0x0025A5BB File Offset: 0x002587BB
		// (set) Token: 0x060055BB RID: 21947 RVA: 0x0025A5C8 File Offset: 0x002587C8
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

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x060055BC RID: 21948 RVA: 0x0025A5D6 File Offset: 0x002587D6
		// (set) Token: 0x060055BD RID: 21949 RVA: 0x0025A5E3 File Offset: 0x002587E3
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

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x060055BE RID: 21950 RVA: 0x0025A5F1 File Offset: 0x002587F1
		// (set) Token: 0x060055BF RID: 21951 RVA: 0x0025A5FE File Offset: 0x002587FE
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

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060055C0 RID: 21952 RVA: 0x0025A60C File Offset: 0x0025880C
		// (set) Token: 0x060055C1 RID: 21953 RVA: 0x0025A619 File Offset: 0x00258819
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

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060055C2 RID: 21954 RVA: 0x0025A627 File Offset: 0x00258827
		// (set) Token: 0x060055C3 RID: 21955 RVA: 0x0025A634 File Offset: 0x00258834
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

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x060055C4 RID: 21956 RVA: 0x0025A642 File Offset: 0x00258842
		// (set) Token: 0x060055C5 RID: 21957 RVA: 0x0025A64F File Offset: 0x0025884F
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

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x060055C6 RID: 21958 RVA: 0x0025A65D File Offset: 0x0025885D
		// (set) Token: 0x060055C7 RID: 21959 RVA: 0x0025A66A File Offset: 0x0025886A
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

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x060055C8 RID: 21960 RVA: 0x0025A678 File Offset: 0x00258878
		// (set) Token: 0x060055C9 RID: 21961 RVA: 0x0025A685 File Offset: 0x00258885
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

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x060055CA RID: 21962 RVA: 0x0025A693 File Offset: 0x00258893
		// (set) Token: 0x060055CB RID: 21963 RVA: 0x0025A6A0 File Offset: 0x002588A0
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

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x060055CC RID: 21964 RVA: 0x0025A6AE File Offset: 0x002588AE
		// (set) Token: 0x060055CD RID: 21965 RVA: 0x0025A6BB File Offset: 0x002588BB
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

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x060055CE RID: 21966 RVA: 0x0025A6C9 File Offset: 0x002588C9
		// (set) Token: 0x060055CF RID: 21967 RVA: 0x0025A6D6 File Offset: 0x002588D6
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

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x060055D0 RID: 21968 RVA: 0x0025A6E4 File Offset: 0x002588E4
		// (set) Token: 0x060055D1 RID: 21969 RVA: 0x0025A6F1 File Offset: 0x002588F1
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

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x060055D2 RID: 21970 RVA: 0x0025A6FF File Offset: 0x002588FF
		// (set) Token: 0x060055D3 RID: 21971 RVA: 0x0025A70C File Offset: 0x0025890C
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

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x060055D4 RID: 21972 RVA: 0x0025A71A File Offset: 0x0025891A
		// (set) Token: 0x060055D5 RID: 21973 RVA: 0x0025A727 File Offset: 0x00258927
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

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x060055D6 RID: 21974 RVA: 0x0025A735 File Offset: 0x00258935
		// (set) Token: 0x060055D7 RID: 21975 RVA: 0x0025A742 File Offset: 0x00258942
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

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060055D8 RID: 21976 RVA: 0x0025A750 File Offset: 0x00258950
		// (set) Token: 0x060055D9 RID: 21977 RVA: 0x0025A75D File Offset: 0x0025895D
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

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060055DA RID: 21978 RVA: 0x0025A76B File Offset: 0x0025896B
		// (set) Token: 0x060055DB RID: 21979 RVA: 0x0025A778 File Offset: 0x00258978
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

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060055DC RID: 21980 RVA: 0x0025A786 File Offset: 0x00258986
		// (set) Token: 0x060055DD RID: 21981 RVA: 0x0025A793 File Offset: 0x00258993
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

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060055DE RID: 21982 RVA: 0x0025A7A1 File Offset: 0x002589A1
		// (set) Token: 0x060055DF RID: 21983 RVA: 0x0025A7AE File Offset: 0x002589AE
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

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x060055E0 RID: 21984 RVA: 0x0025A7BC File Offset: 0x002589BC
		// (set) Token: 0x060055E1 RID: 21985 RVA: 0x0025A7C9 File Offset: 0x002589C9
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

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x060055E2 RID: 21986 RVA: 0x0025A7D7 File Offset: 0x002589D7
		// (set) Token: 0x060055E3 RID: 21987 RVA: 0x0025A7E4 File Offset: 0x002589E4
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

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x060055E4 RID: 21988 RVA: 0x0025A7F2 File Offset: 0x002589F2
		// (set) Token: 0x060055E5 RID: 21989 RVA: 0x0025A7FF File Offset: 0x002589FF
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

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x060055E6 RID: 21990 RVA: 0x0025A80D File Offset: 0x00258A0D
		// (set) Token: 0x060055E7 RID: 21991 RVA: 0x0025A81A File Offset: 0x00258A1A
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

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x060055E8 RID: 21992 RVA: 0x0025A828 File Offset: 0x00258A28
		// (set) Token: 0x060055E9 RID: 21993 RVA: 0x0025A835 File Offset: 0x00258A35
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

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x060055EA RID: 21994 RVA: 0x0025A843 File Offset: 0x00258A43
		// (set) Token: 0x060055EB RID: 21995 RVA: 0x0025A850 File Offset: 0x00258A50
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

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x060055EC RID: 21996 RVA: 0x0025A85E File Offset: 0x00258A5E
		// (set) Token: 0x060055ED RID: 21997 RVA: 0x0025A86B File Offset: 0x00258A6B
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

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x060055EE RID: 21998 RVA: 0x0025A879 File Offset: 0x00258A79
		// (set) Token: 0x060055EF RID: 21999 RVA: 0x0025A886 File Offset: 0x00258A86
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

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x060055F0 RID: 22000 RVA: 0x0025A894 File Offset: 0x00258A94
		// (set) Token: 0x060055F1 RID: 22001 RVA: 0x0025A8A1 File Offset: 0x00258AA1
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

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x060055F2 RID: 22002 RVA: 0x0025A8AF File Offset: 0x00258AAF
		// (set) Token: 0x060055F3 RID: 22003 RVA: 0x0025A8BC File Offset: 0x00258ABC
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

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x060055F4 RID: 22004 RVA: 0x0025A8CA File Offset: 0x00258ACA
		// (set) Token: 0x060055F5 RID: 22005 RVA: 0x0025A8D7 File Offset: 0x00258AD7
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

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x060055F6 RID: 22006 RVA: 0x0025A8E5 File Offset: 0x00258AE5
		// (set) Token: 0x060055F7 RID: 22007 RVA: 0x0025A8F2 File Offset: 0x00258AF2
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

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x060055F8 RID: 22008 RVA: 0x0025A900 File Offset: 0x00258B00
		// (set) Token: 0x060055F9 RID: 22009 RVA: 0x0025A90D File Offset: 0x00258B0D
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

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x060055FA RID: 22010 RVA: 0x0025A91B File Offset: 0x00258B1B
		// (set) Token: 0x060055FB RID: 22011 RVA: 0x0025A928 File Offset: 0x00258B28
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

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x060055FC RID: 22012 RVA: 0x0025A936 File Offset: 0x00258B36
		// (set) Token: 0x060055FD RID: 22013 RVA: 0x0025A943 File Offset: 0x00258B43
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

		// Token: 0x060055FE RID: 22014 RVA: 0x0025A951 File Offset: 0x00258B51
		public void SaveImage(string FileName)
		{
			this.SaveImage(FileName, 300f);
		}

		// Token: 0x060055FF RID: 22015 RVA: 0x0025A960 File Offset: 0x00258B60
		public void SaveImage(string FileName, float dpi)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			this.ooo0OOo_O_.O..Save(FileName, O00O0_oo_.O_._0o_Oo0.(FileName), dpi);
		}

		// Token: 0x06005600 RID: 22016 RVA: 0x0025A9A4 File Offset: 0x00258BA4
		public Image GetImage()
		{
			return this.ooo0OOo_O_.O..GetBarcodeImage(300f);
		}

		// Token: 0x06005601 RID: 22017 RVA: 0x0025A9B6 File Offset: 0x00258BB6
		public Image GetImage(int dpi)
		{
			return this.ooo0OOo_O_.O..GetBarcodeImage((float)dpi);
		}

		// Token: 0x06005602 RID: 22018 RVA: 0x0025A9C5 File Offset: 0x00258BC5
		public void CopyImage()
		{
			Clipboard.SetImage(this.ooo0OOo_O_.O..GetBarcodeImage(300f));
		}

		// Token: 0x06005603 RID: 22019 RVA: 0x0025A9DC File Offset: 0x00258BDC
		public void CopyImage(int dpi)
		{
			Clipboard.SetImage(this.ooo0OOo_O_.O..GetBarcodeImage((float)dpi));
		}

		// Token: 0x06005604 RID: 22020 RVA: 0x0025A9F0 File Offset: 0x00258BF0
		public void DrawOnCanvas(Graphics graphic)
		{
			this.ooo0OOo_O_.O..DrawOnCanvas(graphic);
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x0025A9FE File Offset: 0x00258BFE
		public void DrawOnCanvas(Graphics graphic, float x, float y)
		{
			this.ooo0OOo_O_.O..DrawOnCanvas(graphic, new PointF(x, y));
		}

		// Token: 0x06005606 RID: 22022 RVA: 0x0025AA13 File Offset: 0x00258C13
		public void DrawOnCanvas(Graphics graphic, float x, float y, float Scale)
		{
			this.ooo0OOo_O_.O..DrawOnCanvas(graphic, new PointF(x, y), Scale);
		}

		// Token: 0x06005607 RID: 22023 RVA: 0x0025AA2A File Offset: 0x00258C2A
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022C3 RID: 8899
		private O_00_0 <<EMPTY_NAME>>;
	}
}
