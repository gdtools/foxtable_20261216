using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000260 RID: 608
	[o_00__("2442")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ChildrenCollection : List<Foxtable.WinForm.Control>
	{
		// Token: 0x17000656 RID: 1622
		public Foxtable.WinForm.Control this[string Name]
		{
			get
			{
				try
				{
					foreach (Foxtable.WinForm.Control control in this)
					{
						if (Operators.CompareString(control.Name, Name, true) == 0)
						{
							return control;
						}
					}
				}
				finally
				{
					List<Foxtable.WinForm.Control>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				MessageBox.Show("找不到名称为\"" + Name + "\"的子控件！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return null;
			}
		}

		// Token: 0x17000657 RID: 1623
		public new Foxtable.WinForm.Control this[int index]
		{
			get
			{
				return base[index];
			}
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000B7438 File Offset: 0x000B5638
		public bool Contains(string Name)
		{
			try
			{
				List<Foxtable.WinForm.Control>.Enumerator enumerator = base.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(enumerator.Current.Name, Name, true) == 0)
					{
						return true;
					}
				}
			}
			finally
			{
				List<Foxtable.WinForm.Control>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return false;
		}
	}
}
