using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using RestaurantApi.DTOs;
using RestaurantApi.Models;

namespace RestaurantApi.Services;

public static class PagedResponseFactory
{
    public static PagedResponseDto<T> Create<T>(PagedData<T> page, int currentPage, int pageSize, HttpRequest request)
    {
        var totalPages = page.TotalItems == 0
            ? 0
            : (int)Math.Ceiling((double)page.TotalItems / pageSize);

        return new PagedResponseDto<T>(page.Items, currentPage, pageSize, page.TotalItems, totalPages)
        {
            Links = CreateLinks(request, currentPage, pageSize, totalPages)
        };
    }

    private static IReadOnlyList<ResourceLinkDto> CreateLinks(HttpRequest request, int currentPage, int pageSize, int totalPages)
    {
        var links = new List<ResourceLinkDto>();

        links.Add(new ResourceLinkDto("first", BuildPageUrl(request, 1, pageSize)));
        if (currentPage > 1)
            links.Add(new ResourceLinkDto("prev", BuildPageUrl(request, Math.Max(1, Math.Min(currentPage - 1, Math.Max(totalPages, 1))), pageSize)));

        links.Add(new ResourceLinkDto("self", BuildPageUrl(request, currentPage, pageSize)));

        if (currentPage < totalPages)
            links.Add(new ResourceLinkDto("next", BuildPageUrl(request, currentPage + 1, pageSize)));
        if (totalPages > 0)
            links.Add(new ResourceLinkDto("last", BuildPageUrl(request, totalPages, pageSize)));

        return links;
    }

    private static string BuildPageUrl(HttpRequest request, int page, int pageSize)
    {
        var query = request.Query
            .Where(parameter =>
                !parameter.Key.Equals("page", StringComparison.OrdinalIgnoreCase) &&
                !parameter.Key.Equals("pageSize", StringComparison.OrdinalIgnoreCase))
            .SelectMany(parameter => parameter.Value.Select(value =>
                new KeyValuePair<string, string?>(parameter.Key, value)))
            .Append(new KeyValuePair<string, string?>("page", page.ToString(CultureInfo.InvariantCulture)))
            .Append(new KeyValuePair<string, string?>("pageSize", pageSize.ToString(CultureInfo.InvariantCulture)));

        return QueryHelpers.AddQueryString(request.Path.Value ?? "/", query);
    }
}
