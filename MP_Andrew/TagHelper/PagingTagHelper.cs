using Microsoft.AspNetCore.Razor.TagHelpers;

namespace MP_Andrew.TagHelpers
{
    [HtmlTargetElement("paging", Attributes = "current-page,total-pages,sort-order")]
    public class PagingTagHelper : TagHelper
    {
        [HtmlAttributeName("current-page")]
        public int CurrentPage { get; set; }

        [HtmlAttributeName("total-pages")]
        public int TotalPages { get; set; }

        [HtmlAttributeName("sort-order")]
        public string SortOrder { get; set; }

        [HtmlAttributeName("filter-genre-id")]
        public int? FilterGenreId { get; set; }

        [HtmlAttributeName("filter-performer-id")]
        public int? FilterPerformerId { get; set; }

        [HtmlAttributeName("page-size")]
        public int PageSize { get; set; } = 8;

        [HtmlAttributeName("base-url")]
        public string BaseUrl { get; set; } = "/Home/Index";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            if (TotalPages < 1)
            {
                output.Content.SetHtmlContent("");
                return;
            }

            var content = "";
            string AppendQueryString(string url, string query)
            {
                return url.Contains('?') ? $"{url}&{query}" : $"{url}?{query}";
            }

            for (int i = 1; i <= TotalPages; i++)
            {
                if (i == CurrentPage)
                {
                    content += $"<span class='px-2'><strong>{i}</strong></span>";
                }
                else
                {
                    var url = BaseUrl;
                    url = AppendQueryString(url, $"page={i}&sortOrder={SortOrder}&pageSize={PageSize}");
                    if (FilterGenreId.HasValue)
                        url = AppendQueryString(url, $"filterGenreId={FilterGenreId.Value}");
                    if (FilterPerformerId.HasValue)
                        url = AppendQueryString(url, $"filterPerformerId={FilterPerformerId.Value}");
                    content += $"<a class='px-2' href='{url}'>{i}</a>";
                }
            }
            output.Content.SetHtmlContent(content);
        }
    }
}