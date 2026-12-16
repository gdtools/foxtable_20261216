using System;
using System.ComponentModel;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;

namespace Foxtable
{
	// Token: 0x020000E9 RID: 233
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class HElement : DynamicObject
	{
		// Token: 0x06000CD4 RID: 3284 RVA: 0x0005CF95 File Offset: 0x0005B195
		internal HElement(WebViewer A_0, string A_1)
		{
			this.Oo0___.0Oo0. = A_0;
			this.Oo0___.0Oo0. = A_1;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0005CFAB File Offset: 0x0005B1AB
		internal HElement(WebViewer A_0, string A_1, bool A_2)
		{
			this.Oo0___.0Oo0. = A_0;
			this.Oo0___.0Oo0. = A_1;
			this.Oo0___.0Oo0. = A_2;
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0005CFC8 File Offset: 0x0005B1C8
		public CSSStyle style
		{
			get
			{
				if (this.Oo0___.0Oo0. == null)
				{
					this.Oo0___.0Oo0. = new CSSStyle(this);
				}
				return this.Oo0___.0Oo0.;
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0005CFE4 File Offset: 0x0005B1E4
		private bool <<EMPTY_NAME>>(string A_0)
		{
			string left = A_0.ToLower();
			return Operators.CompareString(left, "attributes", true) == 0 || Operators.CompareString(left, "childNodes", true) == 0 || Operators.CompareString(left, "firstChild", true) == 0 || Operators.CompareString(left, "lastChild", true) == 0 || Operators.CompareString(left, "nextSibling", true) == 0 || Operators.CompareString(left, "ownerDocument", true) == 0 || Operators.CompareString(left, "parentNode", true) == 0 || Operators.CompareString(left, "previousSibling", true) == 0 || Operators.CompareString(left, "__proto__", true) == 0 || Operators.CompareString(left, "constructor", true) == 0 || Operators.CompareString(left, "prototype", true) == 0;
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0005D09C File Offset: 0x0005B29C
		public object localStorage
		{
			get
			{
				return new HStorage(this.Oo0___.0Oo0., "localStorage");
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0005D0AE File Offset: 0x0005B2AE
		public object sessionStorage
		{
			get
			{
				return new HStorage(this.Oo0___.0Oo0., "sessionStorage");
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0005D0C0 File Offset: 0x0005B2C0
		public object length
		{
			get
			{
				string script = string.Format("{0}.length", this.Oo0___.0Oo0.);
				return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
			}
		}

		// Token: 0x17000223 RID: 547
		public object this[int A_0]
		{
			get
			{
				string a_ = string.Format("{0}[{1}]", this.Oo0___.0Oo0., A_0);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0005D11C File Offset: 0x0005B31C
		public object caption
		{
			get
			{
				string a_ = string.Format("{0}.caption", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0005D148 File Offset: 0x0005B348
		public object rows
		{
			get
			{
				string a_ = string.Format("{0}.rows", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_, true);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0005D174 File Offset: 0x0005B374
		public object cells
		{
			get
			{
				string a_ = string.Format("{0}.cells", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_, true);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x0005D1A0 File Offset: 0x0005B3A0
		public object tBodies
		{
			get
			{
				string a_ = string.Format("{0}.tBodies", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_, true);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0005D1CC File Offset: 0x0005B3CC
		public object tHead
		{
			get
			{
				string a_ = string.Format("{0}.tHead", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0005D1F8 File Offset: 0x0005B3F8
		public object dataset
		{
			get
			{
				string a_ = string.Format("{0}.dataset", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0005D224 File Offset: 0x0005B424
		public object validity
		{
			get
			{
				string a_ = string.Format("{0}.validity", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0005D250 File Offset: 0x0005B450
		public object tFoot
		{
			get
			{
				string a_ = string.Format("{0}.tFoot", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0005D27C File Offset: 0x0005B47C
		public object parentElement
		{
			get
			{
				string a_ = string.Format("{0}.parentElement", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0005D2A8 File Offset: 0x0005B4A8
		public object children
		{
			get
			{
				string a_ = string.Format("{0}.children", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_, true);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0005D2D4 File Offset: 0x0005B4D4
		public object firstElementChild
		{
			get
			{
				string a_ = string.Format("{0}.firstElementChild", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0005D300 File Offset: 0x0005B500
		public object lastElementChild
		{
			get
			{
				string a_ = string.Format("{0}.lastElementChild", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0005D32C File Offset: 0x0005B52C
		public object previousElementSibling
		{
			get
			{
				string a_ = string.Format("{0}.previousElementSibling", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x0005D358 File Offset: 0x0005B558
		public object nextElementSibling
		{
			get
			{
				string a_ = string.Format("{0}.nextElementSibling", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0005D382 File Offset: 0x0005B582
		public cssClassList classList
		{
			get
			{
				if (this.Oo0___.0Oo0. == null)
				{
					this.Oo0___.0Oo0. = new cssClassList(this);
				}
				return this.Oo0___.0Oo0.;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x0005D3A0 File Offset: 0x0005B5A0
		public object elements
		{
			get
			{
				string a_ = string.Format("{0}.elements", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., a_)
				{
					Oo_0o._0. = true
				};
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0005D3D4 File Offset: 0x0005B5D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool TryGetMember(GetMemberBinder binder, ref object result)
		{
			bool result2;
			if (this.Oo0___.0Oo0.(binder.Name))
			{
				result2 = false;
			}
			else
			{
				string text;
				if (this.Oo0___.0Oo0.)
				{
					text = string.Format("var elements = {0};", this.Oo0___.0Oo0.);
					text = text + "\r\n" + string.Format("elements[0]?.{0};", binder.Name);
				}
				else
				{
					text = string.Format("{0}.{1}", this.Oo0___.0Oo0., binder.Name);
				}
				if (this.Oo_0o._0.)
				{
					result = new HElement(this.Oo0___.0Oo0., string.Format("{0}.{1}", this.Oo0___.0Oo0., binder.Name));
				}
				else
				{
					result = this.Oo0___.0Oo0..ExecuteScriptAsync(text);
				}
				result2 = true;
			}
			return result2;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0005D484 File Offset: 0x0005B684
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool TrySetMember(SetMemberBinder binder, object value)
		{
			bool result;
			if (this.Oo0___.0Oo0.(binder.Name))
			{
				result = false;
			}
			else
			{
				string text;
				if (value == null)
				{
					text = "null";
				}
				else if (value is string)
				{
					text = JsonConvert.ToString(value.ToString());
				}
				else if (value is bool)
				{
					text = value.ToString().ToLower();
				}
				else
				{
					text = value.ToString();
				}
				string text2;
				if (this.Oo0___.0Oo0.)
				{
					text2 = string.Format("var elements = {0};", this.Oo0___.0Oo0.);
					text2 += "\r\nfor (var el of elements) {";
					text2 = text2 + "\r\n" + string.Format("el.{0}= {1};", binder.Name, text);
					text2 += "\r\n}";
				}
				else
				{
					text2 = string.Format("{0}.{1} = {2}", this.Oo0___.0Oo0., binder.Name, text);
				}
				this.Oo0___.0Oo0..ExecuteScriptAsync(text2);
				result = true;
			}
			return result;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0005D55C File Offset: 0x0005B75C
		public object getAttribute(string AttrName)
		{
			string text;
			if (this.Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.Oo0___.0Oo0.);
				text = text + "\r\n" + string.Format("elements[0]?.getAttribute(\"{0}\");", AttrName);
			}
			else
			{
				text = string.Format("{0}.getAttribute(\"{1}\")", this.Oo0___.0Oo0., AttrName);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(text);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0005D5BC File Offset: 0x0005B7BC
		public object hasAttribute(string attrName)
		{
			string text;
			if (this.Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.Oo0___.0Oo0.);
				text = text + "\r\n" + string.Format("elements[0]?.hasAttribute(\"{0}\");", attrName);
			}
			else
			{
				text = string.Format("{0}.hasAttribute(\"{1}\")", this.Oo0___.0Oo0., attrName);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(text);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0005D61C File Offset: 0x0005B81C
		public object setAttribute(string AttrName, string Value)
		{
			string text;
			if (this.Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.Oo0___.0Oo0.);
				text += "\r\nfor (var el of elements) {";
				text = text + "\r\n" + string.Format("el.setAttribute(\"{0}\",\"{1}\");", AttrName, Value);
				text += "\r\n}";
			}
			else
			{
				text = string.Format("{0}.setAttribute(\"{1}\",\"{2}\")", this.Oo0___.0Oo0., AttrName, Value);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(text);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0005D694 File Offset: 0x0005B894
		public object removeAttribute(string AttrName)
		{
			string text;
			if (this.Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.Oo0___.0Oo0.);
				text += "\r\nfor (var el of elements) {";
				text = text + "\r\n" + string.Format("el.removeAttribute(\"{0}\");", AttrName);
				text += "\r\n}";
			}
			else
			{
				text = string.Format("{0}.removeAttribute(\"{1}\")", this.Oo0___.0Oo0., AttrName);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(text);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0005D70C File Offset: 0x0005B90C
		public object Click()
		{
			string script = string.Format("{0}.click()", this.Oo0___.0Oo0.);
			this.Oo0___.0Oo0..ExecuteScriptAsync(script);
			object result;
			return result;
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0005D738 File Offset: 0x0005B938
		public object normalize()
		{
			string script = string.Format("{0}.normalize()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0005D764 File Offset: 0x0005B964
		public object focus()
		{
			string script = string.Format("{0}.focus()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0005D790 File Offset: 0x0005B990
		public object hasFocus()
		{
			string script = string.Format("{0}.hasFocus()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0005D7BC File Offset: 0x0005B9BC
		public object blur()
		{
			string script = string.Format("{0}.blur()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0005D7E8 File Offset: 0x0005B9E8
		public object select()
		{
			string script = string.Format("{0}.select()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0005D814 File Offset: 0x0005BA14
		public object prompt(params string[] args)
		{
			string script = "";
			if (args.Length == 0)
			{
				script = string.Format("{0}.prompt()", this.Oo0___.0Oo0.);
			}
			else if (args.Length == 1)
			{
				script = string.Format("{0}.prompt({1})", this.Oo0___.0Oo0., JsonConvert.ToString(args[0]));
			}
			else if (args.Length == 2)
			{
				script = string.Format("{0}.prompt({1},{2})", this.Oo0___.0Oo0., JsonConvert.ToString(args[0]), JsonConvert.ToString(args[1]));
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0005D894 File Offset: 0x0005BA94
		public object print()
		{
			string script = string.Format("{0}.print()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0005D8C0 File Offset: 0x0005BAC0
		public object alert(string message)
		{
			message = JsonConvert.ToString(message);
			string script = string.Format("{0}.alert({1})", this.Oo0___.0Oo0., message);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0005D8F4 File Offset: 0x0005BAF4
		public object confirm(string message)
		{
			message = JsonConvert.ToString(message);
			string script = string.Format("{0}.confirm({1})", this.Oo0___.0Oo0., message);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0005D928 File Offset: 0x0005BB28
		public object atob(string str)
		{
			str = JsonConvert.ToString(str);
			string script = string.Format("{0}.atob({1})", this.Oo0___.0Oo0., str);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0005D95C File Offset: 0x0005BB5C
		public object btoa(string encodedStr)
		{
			encodedStr = JsonConvert.ToString(encodedStr);
			string script = string.Format("{0}.btoa({1})", this.Oo0___.0Oo0., encodedStr);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0005D990 File Offset: 0x0005BB90
		public object scrollIntoView(object arg = null)
		{
			string script;
			if (arg == null)
			{
				script = string.Format("{0}.scrollIntoView()", this.Oo0___.0Oo0.);
			}
			else if (arg is bool)
			{
				string arg2 = "false";
				if (Conversions.ToBoolean(arg))
				{
					arg2 = "true";
				}
				script = string.Format("{0}.scrollIntoView({1})", this.Oo0___.0Oo0., arg2);
			}
			else
			{
				string arg3 = JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(arg));
				script = string.Format("{0}.scrollIntoView({1})", this.Oo0___.0Oo0., arg3);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0005DA10 File Offset: 0x0005BC10
		public Task<object> createCaption()
		{
			HElement.ooOoooo0 ooOoooo = default(HElement.ooOoooo0);
			ooOoooo.o_ooo.Oo_0. = this;
			ooOoooo.o_ooo.Oo_0. = -1;
			ooOoooo.o_ooo.Oo_0. = AsyncTaskMethodBuilder<object>.Create();
			ooOoooo.o_ooo.Oo_0..Start<HElement.ooOoooo0>(ref ooOoooo);
			return ooOoooo.o_ooo.Oo_0..Task;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0005DA5C File Offset: 0x0005BC5C
		public Task<object> createTFoot()
		{
			HElement.ooOoOoO ooOoOoO = default(HElement.ooOoOoO);
			ooOoOoO.OO_O.oO. = this;
			ooOoOoO.OO_O.oO. = -1;
			ooOoOoO.o_ooo.Oo_0. = AsyncTaskMethodBuilder<object>.Create();
			ooOoOoO.o_ooo.Oo_0..Start<HElement.ooOoOoO>(ref ooOoOoO);
			return ooOoOoO.o_ooo.Oo_0..Task;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0005DAA8 File Offset: 0x0005BCA8
		public Task<object> createTHead()
		{
			HElement.OOO0oo_ ooo0oo_ = default(HElement.OOO0oo_);
			ooo0oo_.OO_O.oO. = this;
			ooo0oo_.OO_O.oO. = -1;
			ooo0oo_.OO_O.oO. = AsyncTaskMethodBuilder<object>.Create();
			ooo0oo_.OO_O.oO..Start<HElement.OOO0oo_>(ref ooo0oo_);
			return ooo0oo_.OO_O.oO..Task;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0005DAF4 File Offset: 0x0005BCF4
		public object deleteCaption()
		{
			string script = string.Format("{0}.deleteCaption();", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0005DB20 File Offset: 0x0005BD20
		public object deleteTFoot()
		{
			string script = string.Format("{0}.deleteTFoot();", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0005DB4C File Offset: 0x0005BD4C
		public object deleteTHead()
		{
			string script = string.Format("{0}.deleteTHead();", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0005DB78 File Offset: 0x0005BD78
		public object deleteRow(int index)
		{
			string script = string.Format("{0}.deleteRow({1});", this.Oo0___.0Oo0., index);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0005DBA8 File Offset: 0x0005BDA8
		public Task<object> insertRow(int index)
		{
			HElement.o__00oO o__00oO = default(HElement.o__00oO);
			o__00oO.o.0oO0oo0_oOOO. = this;
			o__00oO.O0_O0_.oOo0. = index;
			o__00oO.o.0oO0oo0_oOOO. = -1;
			o__00oO.o.0oO0oo0_oOOO. = AsyncTaskMethodBuilder<object>.Create();
			o__00oO.o.0oO0oo0_oOOO..Start<HElement.o__00oO>(ref o__00oO);
			return o__00oO.o.0oO0oo0_oOOO..Task;
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0005DBFC File Offset: 0x0005BDFC
		public object deleteCell(int index)
		{
			string script = string.Format("{0}.deleteCell({1});", this.Oo0___.0Oo0., index);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0005DC2C File Offset: 0x0005BE2C
		public Task<object> insertCell(int index)
		{
			HElement.oOo_ oOo_ = default(HElement.oOo_);
			oOo_.o.oOo0Oo. = this;
			oOo_.o0.o_. = index;
			oOo_.o.0oO0oo0_oOOO. = -1;
			oOo_.o.0oO0oo0_oOOO. = AsyncTaskMethodBuilder<object>.Create();
			oOo_.o.0oO0oo0_oOOO..Start<HElement.oOo_>(ref oOo_);
			return oOo_.o.0oO0oo0_oOOO..Task;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0005DC7F File Offset: 0x0005BE7F
		public object getElementsByClassName(string className)
		{
			return new HElement(this.Oo0___.0Oo0., string.Format("{0}.getElementsByClassName(\"{1}\")", this.Oo0___.0Oo0., className), true);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0005DC9E File Offset: 0x0005BE9E
		public object getElementsByTagName(string tagName)
		{
			return new HElement(this.Oo0___.0Oo0., string.Format("{0}.getElementsByTagName(\"{1}\")", this.Oo0___.0Oo0., tagName), true);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0005DCBD File Offset: 0x0005BEBD
		public object querySelector(string cssSelector)
		{
			return new HElement(this.Oo0___.0Oo0., string.Format("{0}.querySelector(\"{1}\")", this.Oo0___.0Oo0., cssSelector));
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0005DCDB File Offset: 0x0005BEDB
		public object querySelectorAll(string cssSelector)
		{
			return new HElement(this.Oo0___.0Oo0., string.Format("{0}.querySelectorAll(\"{1}\")", this.Oo0___.0Oo0., cssSelector));
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0005DCF9 File Offset: 0x0005BEF9
		public object closest(string cssSelector)
		{
			return new HElement(this.Oo0___.0Oo0., string.Format("{0}.closest(\"{1}\")", this.Oo0___.0Oo0., cssSelector));
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0005DD18 File Offset: 0x0005BF18
		public object matches(string selectors)
		{
			string script = string.Format("{0}.matches(\"{1}\")", this.Oo0___.0Oo0., selectors);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0005DD44 File Offset: 0x0005BF44
		public object reset()
		{
			string script = string.Format("{0}.reset()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0005DD70 File Offset: 0x0005BF70
		public Task<bool> IsNull()
		{
			HElement.oO0ooO_ oO0ooO_ = default(HElement.oO0ooO_);
			oO0ooO_.o.oOo0Oo. = this;
			oO0ooO_.o.oOo0Oo. = -1;
			oO0ooO_.o.oOo0Oo. = AsyncTaskMethodBuilder<bool>.Create();
			oO0ooO_.o.oOo0Oo..Start<HElement.oO0ooO_>(ref oO0ooO_);
			return oO0ooO_.o.oOo0Oo..Task;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0005DDBC File Offset: 0x0005BFBC
		public Task<bool> checkValidity()
		{
			HElement.Ooo0o_00O ooo0o_00O = default(HElement.Ooo0o_00O);
			ooo0o_00O.O__o.0o0o. = this;
			ooo0o_00O.O__o.0o0o. = -1;
			ooo0o_00O.O__o.0o0o. = AsyncTaskMethodBuilder<bool>.Create();
			ooo0o_00O.O__o.0o0o..Start<HElement.Ooo0o_00O>(ref ooo0o_00O);
			return ooo0o_00O.O__o.0o0o..Task;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0005DE08 File Offset: 0x0005C008
		public Task<bool> reportValidity()
		{
			HElement.oo_0O0oo oo_0O0oo = default(HElement.oo_0O0oo);
			oo_0O0oo.O__o.0o0o. = this;
			oo_0O0oo.O__o.0o0o. = -1;
			oo_0O0oo.O__o.0o0o. = AsyncTaskMethodBuilder<bool>.Create();
			oo_0O0oo.O__o.0o0o..Start<HElement.oo_0O0oo>(ref oo_0O0oo);
			return oo_0O0oo.O__o.0o0o..Task;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0005DE54 File Offset: 0x0005C054
		public object setCustomValidity(string message)
		{
			object obj = JsonConvert.ToString(message);
			string script = string.Format("{0}.setCustomValidity({1})", this.Oo0___.0Oo0., RuntimeHelpers.GetObjectValue(obj));
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0005DE8C File Offset: 0x0005C08C
		public Task<bool> hasOwnProperty(string propertyName)
		{
			HElement.o__oO0 o__oO = default(HElement.o__oO0);
			o__oO.o0o._0o_0_0_O0. = this;
			o__oO.o0o._0o_0_0_O0. = propertyName;
			o__oO.o0o._0o_0_0_O0. = -1;
			o__oO.o0o._0o_0_0_O0. = AsyncTaskMethodBuilder<bool>.Create();
			o__oO.o0o._0o_0_0_O0..Start<HElement.o__oO0>(ref o__oO);
			return o__oO.o0o._0o_0_0_O0..Task;
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0005DEE0 File Offset: 0x0005C0E0
		public object addEventListener(string eventName, string jsCodeorFunction)
		{
			string script;
			if (jsCodeorFunction.Contains("function") || jsCodeorFunction.Contains("=>") || jsCodeorFunction.Contains("{") || jsCodeorFunction.Contains("}"))
			{
				object obj = JsonConvert.ToString(jsCodeorFunction);
				script = string.Format("{0}.addEventListener(\"{1}\", {2})", this.Oo0___.0Oo0., eventName, RuntimeHelpers.GetObjectValue(obj));
			}
			else
			{
				script = string.Format("{0}.addEventListener(\"{1}\", {2})", this.Oo0___.0Oo0., eventName, jsCodeorFunction);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0005DF64 File Offset: 0x0005C164
		public object removeEventListener(string eventName, string functionName)
		{
			string script = string.Format("{0}.removeEventListener(\"{1}\", {2})", this.Oo0___.0Oo0., eventName, functionName);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x0005DF90 File Offset: 0x0005C190
		public object ComputedStyle
		{
			get
			{
				object value = string.Format("getComputedStyle({0})", this.Oo0___.0Oo0.);
				return new HElement(this.Oo0___.0Oo0., Conversions.ToString(value));
			}
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0005DFC0 File Offset: 0x0005C1C0
		public object getBoundingClientRect()
		{
			string script = string.Format("JSON.parse(JSON.stringify({0}.getBoundingClientRect()))", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0005DFEC File Offset: 0x0005C1EC
		public object scrollTo(int x, int y)
		{
			string script = string.Format("{0}.scrollTo({1},{2})", this.Oo0___.0Oo0., x, y);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0005E024 File Offset: 0x0005C224
		public object scrollBy(int x, int y)
		{
			string script = string.Format("{0}.scrollBy({1},{2})", this.Oo0___.0Oo0., x, y);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0005E05C File Offset: 0x0005C25C
		public object insertAdjacentHTML(string position, string html)
		{
			object obj = JsonConvert.ToString(html);
			string script = string.Format("{0}.insertAdjacentHTML(\"{1}\", {2})", this.Oo0___.0Oo0., position, RuntimeHelpers.GetObjectValue(obj));
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0005E094 File Offset: 0x0005C294
		public object insertAdjacentText(string position, string text)
		{
			object obj = JsonConvert.ToString(text);
			string script = string.Format("{0}.insertAdjacentText(\"{1}\", {2})", this.Oo0___.0Oo0., position, RuntimeHelpers.GetObjectValue(obj));
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0005E0CC File Offset: 0x0005C2CC
		public object files
		{
			get
			{
				string script = new XCData("\nJSON.parse(JSON.stringify(Array.from(").Value + this.Oo0___.0Oo0. + new XCData(".files).map(f => ({\n    name: f.name,\n    size: f.size,\n    type: f.type,\n    lastModified: f.lastModified,\n    lastModifiedDate: f.lastModifiedDate ? f.lastModifiedDate.toISOString() : null,\n    webkitRelativePath: f.webkitRelativePath || null\n}))))\n").Value;
				return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0005E110 File Offset: 0x0005C310
		public object submit()
		{
			string script = string.Format("{0}.submit()", this.Oo0___.0Oo0.);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0005E13C File Offset: 0x0005C33C
		public object requestSubmit(HElement button = null)
		{
			string script;
			if (button == null)
			{
				script = string.Format("{0}.requestSubmit()", this.Oo0___.0Oo0.);
			}
			else
			{
				script = string.Format("{0}.requestSubmit({1})", this.Oo0___.0Oo0., button.Oo0___.0Oo0.);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0005E184 File Offset: 0x0005C384
		public object stepUp(int step)
		{
			string script = string.Format("{0}.stepUp({1})", this.Oo0___.0Oo0., step);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0005E1B4 File Offset: 0x0005C3B4
		public object stepDown(int step)
		{
			string script = string.Format("{0}.stepDown({1})", this.Oo0___.0Oo0., step);
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0005E1E4 File Offset: 0x0005C3E4
		public object setSelectionRange(int start, int end, string direction = null)
		{
			string script;
			if (direction != null)
			{
				script = string.Format("{0}.setSelectionRange({1}, {2}, '{3}')", new object[]
				{
					this.Oo0___.0Oo0.,
					start,
					end,
					direction
				});
			}
			else
			{
				script = string.Format("{0}.setSelectionRange({1}, {2})", this.Oo0___.0Oo0., start, end);
			}
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0005E250 File Offset: 0x0005C450
		public object setRangeText(string replacement)
		{
			object obj = JsonConvert.ToString(replacement);
			string script = string.Format("{0}.setRangeText({1})", this.Oo0___.0Oo0., RuntimeHelpers.GetObjectValue(obj));
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0005E288 File Offset: 0x0005C488
		public object setRangeText(string replacement, int start, int end)
		{
			object obj = JsonConvert.ToString(replacement);
			string script = string.Format("{0}.setRangeText({1}, {2}, {3})", new object[]
			{
				this.Oo0___.0Oo0.,
				obj,
				start,
				end
			});
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0005E2D8 File Offset: 0x0005C4D8
		public object setRangeText(string replacement, int start, int end, string selectMode)
		{
			object obj = JsonConvert.ToString(replacement);
			string script = string.Format("{0}.setRangeText({1}, {2}, {3}, '{4}')", new object[]
			{
				this.Oo0___.0Oo0.,
				obj,
				start,
				end,
				selectMode
			});
			return this.Oo0___.0Oo0..ExecuteScriptAsync(script);
		}

		// Token: 0x040004EA RID: 1258
		internal WebViewer <<EMPTY_NAME>>;

		// Token: 0x040004EB RID: 1259
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040004EC RID: 1260
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040004ED RID: 1261
		internal string <<EMPTY_NAME>>;

		// Token: 0x040004EE RID: 1262
		private CSSStyle <<EMPTY_NAME>>;

		// Token: 0x040004EF RID: 1263
		private cssClassList <<EMPTY_NAME>>;
	}
}
