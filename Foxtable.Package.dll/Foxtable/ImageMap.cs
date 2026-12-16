using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000314 RID: 788
	[o_00__("0583")]
	[ComVisible(true)]
	public class ImageMap : Dictionary<string, string>
	{
		// Token: 0x06002AEF RID: 10991 RVA: 0x0012DDCB File Offset: 0x0012BFCB
		public new void Add(string Value, string ImageFile)
		{
			base.Add(Value, ImageFile);
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x0012DDD8 File Offset: 0x0012BFD8
		internal string ImageKeys
		{
			get
			{
				string text = "";
				try
				{
					foreach (string str in base.Keys)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "|";
						}
						text += str;
					}
				}
				finally
				{
					Dictionary<string, string>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return text;
			}
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x0012DE50 File Offset: 0x0012C050
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IDictionary <<EMPTY_NAME>>()
		{
			Dictionary<string, Image> dictionary = new Dictionary<string, Image>();
			try
			{
				foreach (string key in base.Keys)
				{
					dictionary.Add(key, OO_00oOO.GetImage(base[key]));
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return dictionary;
		}
	}
}
