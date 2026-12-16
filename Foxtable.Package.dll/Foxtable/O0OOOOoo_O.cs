using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000055 RID: 85
	internal class O0OOOOoo_O : UITypeEditor
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x00007B04 File Offset: 0x00005D04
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

		// Token: 0x060002E5 RID: 741 RVA: 0x00007B2C File Offset: 0x00005D2C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			int num;
			object result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (context != null && context.Instance != null && provider != null)
				{
					goto IL_20;
				}
				IL_17:
				num2 = 3;
				result = value;
				goto IL_D5;
				IL_20:
				num2 = 4;
				this.wfes = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				IL_3D:
				num2 = 5;
				if (this.wfes != null)
				{
					goto IL_50;
				}
				IL_47:
				num2 = 6;
				result = value;
				goto IL_D5;
				IL_50:
				num2 = 7;
				this.dlg = new OpenFileDialog();
				IL_5D:
				num2 = 8;
				this.dlg.Filter = O00O0_oo_.oo0Oo.0___oOoO.();
				IL_6F:
				num2 = 9;
				this.dlg.FilterIndex = 0;
				IL_7E:
				num2 = 10;
				if (this.dlg.ShowDialog() != DialogResult.OK)
				{
					goto IL_CB;
				}
				IL_8F:
				num2 = 11;
				string text = O0_0_O__.o_0O_0oo.oo0.(this.dlg.FileName);
				IL_A4:
				num2 = 12;
				if (Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_BF;
				}
				IL_B7:
				num2 = 13;
				result = text;
				goto IL_D5;
				IL_BF:
				num2 = 15;
				result = RuntimeHelpers.GetObjectValue(value);
				goto IL_D5;
				IL_CB:
				num2 = 17;
				result = RuntimeHelpers.GetObjectValue(value);
				IL_D5:
				goto IL_16F;
				IL_DA:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_130:
				goto IL_164;
				IL_132:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_142:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_132;
			}
			IL_164:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_16F:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00007CD0 File Offset: 0x00005ED0
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00007CD4 File Offset: 0x00005ED4
		public override void PaintValue(PaintValueEventArgs e)
		{
			string text = Conversions.ToString(e.Value);
			if (Operators.CompareString(text, "", true) > 0)
			{
				Image image = OO_00oOO.GetImage(text);
				if (image != null)
				{
					e.Graphics.DrawImage(image, e.Bounds);
				}
			}
		}

		// Token: 0x04000075 RID: 117
		private IWindowsFormsEditorService wfes;

		// Token: 0x04000076 RID: 118
		private OpenFileDialog dlg;
	}
}
