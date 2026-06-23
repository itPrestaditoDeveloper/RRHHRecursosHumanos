using BaseTemplate.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;
using System.Web.UI.WebControls;
using BaseTemplate.Classes.Reflection;
using BaseTemplate.Helpers.Reflection;

namespace BaseTemplate.Helpers
{
    public static class HtmlHelpers
    {
        public static MvcHtmlString TranslatedLabelFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object htmlAttributes)
        {
            return TranslatedLabelFor(html, expression, new RouteValueDictionary(htmlAttributes));
        }

        public static MultiLanguageAttribute MethodProperties(PropertyInfo[] properties, string FieldName, MultiLanguageAttribute attr)
        {
            if (attr != null) return attr;
            try
            {
                var splitFieldName = FieldName.Split('.');
                if (splitFieldName.Count() > 1) attr = properties.FirstOrDefault(x => x.Name == splitFieldName[1]).GetCustomAttribute<MultiLanguageAttribute>();
                else attr = properties.FirstOrDefault(x => x.Name == FieldName).GetCustomAttribute<MultiLanguageAttribute>();
            }
            catch (Exception)
            {
                for (var y = 0; y < properties.Count(); y++)
                {
                    var model = properties[y].PropertyType;
                    attr = MethodProperties(model.GetProperties(), FieldName, attr);
                }
            }
            return attr;
        }

        public static MvcHtmlString TranslatedLabelFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, IDictionary<string, object> htmlAttributes)
        {
            var htmlFieldName = ExpressionHelper.GetExpressionText(expression);
            var labelText = "";
            MultiLanguageAttribute multiLanguageAttribute = null;

            try
            {
                var properties = typeof(TModel).GetProperties();
                multiLanguageAttribute = MethodProperties(properties, htmlFieldName, multiLanguageAttribute);
            }
            catch (Exception)
            {
                multiLanguageAttribute = typeof(TModel).GetProperties().FirstOrDefault(x => x.Name == htmlFieldName).GetCustomAttribute<MultiLanguageAttribute>();
            }
            if (multiLanguageAttribute != null) labelText = MultiLanguageManager.GetTranslatedMessage(multiLanguageAttribute.NumericKey);

            if (String.IsNullOrEmpty(labelText)) return MvcHtmlString.Empty;

            var tag = new TagBuilder("label");
            tag.MergeAttributes(htmlAttributes);
            tag.Attributes.Add("data-IdDicitionary", multiLanguageAttribute?.NumericKey.ToString() ?? "");
            tag.Attributes.Add("data-class", multiLanguageAttribute != null ? "Label-ML" : "");
            tag.Attributes.Add("for", html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldId(htmlFieldName));
            tag.SetInnerText(labelText);
            return MvcHtmlString.Create(tag.ToString(TagRenderMode.Normal));
        }

        public static IHtmlString DisplayTranslatedMessage(this HtmlHelper html, int idKeyDictionary)
        {
            var labelText = "";
            labelText = MultiLanguageManager.GetTranslatedMessage(idKeyDictionary);
            if (String.IsNullOrEmpty(labelText)) return MvcHtmlString.Empty;

            var tag = new TagBuilder("xml");
            tag.SetInnerText(labelText);
            tag.Attributes.Add("data-IdDicitionary", idKeyDictionary.ToString().Trim());
            tag.Attributes.Add("title", idKeyDictionary.ToString().Trim());
            tag.Attributes.Add("data-class", "Label-ML");
            return MvcHtmlString.Create(tag.ToString(TagRenderMode.Normal));
        }

        public static IHtmlString DisplayRawTranslatedMessage(this HtmlHelper html, int idKeyDictionary)
        {
            var labelText = "";
            labelText = MultiLanguageManager.GetTranslatedMessage(idKeyDictionary);
            if (String.IsNullOrEmpty(labelText)) return MvcHtmlString.Empty;
            return MvcHtmlString.Create(labelText);
        }

        /*-----------------------------------------------------------------------------------------------*/
        public static MvcHtmlString ListMenuStatus(this HtmlHelper helper, object property, RouteValueDictionary routevalues,UrlHelper url, List<StatusMenu> menuExtraMenus = null )
        {
            var stringMenu = "";
            IDictionary<string, object> htmlAttributes;
            
            var estado = property.GetType().GetProperty("Estado")?.GetValue(property,null)??null;
            if (estado != null)
            {
                var menu = estado as StatusSupport;
                //var url = new UrlHelper(HttpContext.Current.Request.RequestContext);
                stringMenu = menu.Accions.Aggregate(stringMenu,
                    (current, actions) =>
                        current +
                        (!actions.Ajax
                            ? $"<li style='display: {(actions.Display?"block":"none")};'>{helper.ActionLink($"{actions.Name}", $"{actions.Action}",routevalues, new Dictionary<string, object> { { "data-edit", "" } })}</li>"
                            : $"<li style='display: block;'><a href='#' data-url='{url.Action($"{actions.Action}", helper.ViewBag.ControllerName, routevalues)}' data-delete >{actions.Name}</a></li>"));
            }
            else
            {
                if(menuExtraMenus != null && !menuExtraMenus.Any(x=>x.Name == "Editar"))
                    stringMenu += $"<li>{helper.ActionLink("Editar", "Edit", routevalues)}</li>";
            }

            if (menuExtraMenus == null) return MvcHtmlString.Create(stringMenu);
            foreach (var menuExtraMenu in menuExtraMenus)
            {
                var tag = new TagBuilder("li");
                tag.Attributes.Add("style", "display: block;");
                tag.InnerHtml = helper.ActionLink(menuExtraMenu.Name, $"{menuExtraMenu.Action}", routevalues, null).ToString();
                stringMenu = $"{stringMenu}" + tag.ToString(TagRenderMode.Normal);
            }
            return MvcHtmlString.Create(stringMenu);
        }

        
        /*------------------------------------------------------------------------------------------*/
    }
}