using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200004A RID: 74
	internal class o00O_o_____O : UITypeEditor
	{
		// Token: 0x060002BE RID: 702 RVA: 0x00006488 File Offset: 0x00004688
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			UITypeEditorEditStyle result;
			if (context != null && context.Instance != null)
			{
				result = UITypeEditorEditStyle.Modal;
			}
			else
			{
				result = base.GetEditStyle(context);
			}
			return result;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000064B0 File Offset: 0x000046B0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			int num;
			object objectValue;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (context == null || context.Instance == null || provider == null)
				{
					goto IL_1B5;
				}
				IL_20:
				num2 = 4;
				string text = Application.ProductVersion.Replace(".", "");
				IL_38:
				num2 = 5;
				char value2 = '0';
				IL_3E:
				num2 = 6;
				char[] array = new char[1];
				IL_48:
				num2 = 7;
				string text2 = "";
				IL_51:
				num2 = 8;
				array[0] = '.';
				IL_59:
				num2 = 9;
				string[] array2 = null;
				IL_5F:
				num2 = 10;
				array2 = text.Split(new char[]
				{
					array[0]
				});
				IL_78:
				num2 = 11;
				int num3;
				if (!(array2[0].Length > 0 & num3 >= 0))
				{
					goto IL_F2;
				}
				IL_92:
				num2 = 12;
				array2[0] = O__OO0__O.O.__.(array2[0]);
				IL_A2:
				num2 = 13;
				if (array2[0].Length <= num3)
				{
					goto IL_CC;
				}
				IL_B2:
				num2 = 14;
				text2 = Conversions.ToString(array2[0][num3]);
				goto IL_15D;
				IL_CC:
				num2 = 16;
				if (array2[0].Length != num3)
				{
					goto IL_EA;
				}
				IL_DC:
				num2 = 17;
				text2 = Conversions.ToString(value2);
				goto IL_15D;
				IL_EA:
				num2 = 19;
				text2 = null;
				goto IL_15D;
				IL_F2:
				num2 = 21;
				if (!(array2.Length > 1 & num3 < 0))
				{
					goto IL_143;
				}
				IL_104:
				num2 = 22;
				if (array2[1].Length < Math.Abs(num3))
				{
					goto IL_137;
				}
				IL_119:
				num2 = 23;
				text2 = Conversions.ToString(array2[1][Math.Abs(num3) - 1]);
				goto IL_15D;
				IL_137:
				num2 = 25;
				text2 = "0";
				goto IL_15D;
				IL_143:
				num2 = 27;
				if (num3 >= 0)
				{
					goto IL_157;
				}
				IL_14B:
				num2 = 28;
				text2 = "0";
				goto IL_15D;
				IL_157:
				num2 = 30;
				text2 = null;
				IL_15D:
				num2 = 31;
				num3 = 0;
				IL_163:
				num2 = 32;
				if (Operators.CompareString(text2, "", true) <= 0)
				{
					goto IL_1B5;
				}
				IL_176:
				num2 = 33;
				string text3 = text2;
				for (int i = 0; i < text3.Length; i = checked(i + 1))
				{
					string @string = Conversions.ToString(text3[i]);
					IL_192:
					num2 = 34;
					num3 += Strings.Asc(@string);
					IL_1A1:
					num2 = 35;
				}
				IL_1B5:
				num2 = 36;
				objectValue = RuntimeHelpers.GetObjectValue(value);
				IL_1BF:
				num2 = 37;
				if (context == null || context.Instance == null || provider == null)
				{
					goto IL_373;
				}
				IL_1D9:
				num2 = 39;
				string text4 = Application.ProductVersion.Replace(".", "");
				IL_1F2:
				num2 = 40;
				char value3 = '0';
				IL_1F9:
				num2 = 41;
				char[] array3 = new char[1];
				IL_204:
				num2 = 42;
				string text5 = "";
				IL_20E:
				num2 = 43;
				array3[0] = '.';
				IL_217:
				num2 = 44;
				string[] array4 = null;
				IL_21D:
				num2 = 45;
				array4 = text4.Split(new char[]
				{
					array3[0]
				});
				IL_236:
				num2 = 46;
				int num4;
				if (!(array4[0].Length > 0 & num4 >= 0))
				{
					goto IL_2B0;
				}
				IL_250:
				num2 = 47;
				array4[0] = O__OO0__O.O.__.(array4[0]);
				IL_260:
				num2 = 48;
				if (array4[0].Length <= num4)
				{
					goto IL_28A;
				}
				IL_270:
				num2 = 49;
				text5 = Conversions.ToString(array4[0][num4]);
				goto IL_31B;
				IL_28A:
				num2 = 51;
				if (array4[0].Length != num4)
				{
					goto IL_2A8;
				}
				IL_29A:
				num2 = 52;
				text5 = Conversions.ToString(value3);
				goto IL_31B;
				IL_2A8:
				num2 = 54;
				text5 = null;
				goto IL_31B;
				IL_2B0:
				num2 = 56;
				if (!(array4.Length > 1 & num4 < 0))
				{
					goto IL_301;
				}
				IL_2C2:
				num2 = 57;
				if (array4[1].Length < Math.Abs(num4))
				{
					goto IL_2F5;
				}
				IL_2D7:
				num2 = 58;
				text5 = Conversions.ToString(array4[1][Math.Abs(num4) - 1]);
				goto IL_31B;
				IL_2F5:
				num2 = 60;
				text5 = "0";
				goto IL_31B;
				IL_301:
				num2 = 62;
				if (num4 >= 0)
				{
					goto IL_315;
				}
				IL_309:
				num2 = 63;
				text5 = "0";
				goto IL_31B;
				IL_315:
				num2 = 65;
				text5 = null;
				IL_31B:
				num2 = 66;
				num4 = 0;
				IL_321:
				num2 = 67;
				if (Operators.CompareString(text5, "", true) <= 0)
				{
					goto IL_373;
				}
				IL_334:
				num2 = 68;
				string text6 = text5;
				for (int j = 0; j < text6.Length; j = checked(j + 1))
				{
					string string2 = Conversions.ToString(text6[j]);
					IL_350:
					num2 = 69;
					num4 += Strings.Asc(string2);
					IL_35F:
					num2 = 70;
				}
				IL_373:
				goto IL_4E1;
				IL_378:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_4A2:
				goto IL_4D6;
				IL_4A4:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4B4:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4A4;
			}
			IL_4D6:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_4E1:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return objectValue;
		}

		// Token: 0x0400006D RID: 109
		private IWindowsFormsEditorService <<EMPTY_NAME>>;

		// Token: 0x0400006E RID: 110
		private o\u3002\u3000\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;
	}
}
