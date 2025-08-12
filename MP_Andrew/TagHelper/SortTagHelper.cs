using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Threading.Tasks;

namespace MP_Andrew.TagHelpers
{
    [HtmlTargetElement("th", Attributes = "sort-field")]
    public class SortTagHelper : TagHelper
    {
        [HtmlAttributeName("sort-field")]
        public string SortField { get; set; }

        [HtmlAttributeName("sort-order")]
        public string SortOrder { get; set; }

        [HtmlAttributeName("page")]
        public int Page { get; set; } = 1;

        [HtmlAttributeName("filter-genre-id")]
        public int? FilterGenreId { get; set; }

        [HtmlAttributeName("filter-performer-id")]
        public int? FilterPerformerId { get; set; }

        [HtmlAttributeName("page-size")]
        public int PageSize { get; set; } = 8;

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var newOrder = SortOrder == $"{SortField}_desc"
                ? $"{SortField}_asc"
                : $"{SortField}_desc";

            var url = $"/Home/Index?sortOrder={newOrder}&page={Page}&pageSize={PageSize}";
            if (FilterGenreId.HasValue)
                url += $"&filterGenreId={FilterGenreId.Value}";
            if (FilterPerformerId.HasValue)
                url += $"&filterPerformerId={FilterPerformerId.Value}";

            output.TagName = "th";
            var childContent = await output.GetChildContentAsync();
            var link = $"<a href='{url}' style='text-decoration:none;color:inherit'>{childContent.GetContent()}</a>";
            output.Content.SetHtmlContent(link);
        }
    }
}