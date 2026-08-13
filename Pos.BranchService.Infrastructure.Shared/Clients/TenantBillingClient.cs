using Pos.BranchService.Application.Exceptions;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Interfaces.Clients;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Pos.BranchService.Infrastructure.Shared.Clients
{
    public class TenantBillingClient : ITenantBillingClient
    {
        private readonly HttpClient _httpClient;
        private readonly ICurrentUserService _currentUserService;

        public TenantBillingClient(HttpClient httpClient,ICurrentUserService currentUserService)
        {
            _httpClient = httpClient;
            _currentUserService = currentUserService;
        }

        public async Task<IncreaseBranchUsageResult> IncreaseBranchUsageAsync(IncreaseBranchUsageRequest request, CancellationToken cancellationToken)
        {
            var accessToken = _currentUserService.AccessToken;

            if (string.IsNullOrWhiteSpace(accessToken))
                throw new ApiException("Access token is missing.");

            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/tenants/usage/increase-branch");

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            httpRequest.Content = JsonContent.Create(request);

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new ApiException(
                    $"Tenant Billing request failed. StatusCode: {(int)response.StatusCode}. Response: {responseBody}");

            var apiResponse = JsonSerializer.Deserialize<Response<IncreaseBranchUsageResult>>(
                responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse == null)
                throw new ApiException("Tenant Billing returned an empty response.");

            if (!apiResponse.Succeeded)
                throw new ApiException("Tenant Billing rejected branch usage increase.");

            if (apiResponse.Data == null)
                throw new ApiException("Tenant Billing returned empty usage result.");

            return apiResponse.Data;
        }

        public async Task<DecreaseBranchUsageResult> DecreaseBranchUsageAsync(DecreaseBranchUsageRequest request, CancellationToken cancellationToken)
        {
            var accessToken = _currentUserService.AccessToken;

            if (string.IsNullOrWhiteSpace(accessToken))
                throw new ApiException("Access token is missing.");

            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/tenants/usage/decrease-branch");

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            httpRequest.Content = JsonContent.Create(request);

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new ApiException(
                    $"Tenant Billing request failed. StatusCode: {(int)response.StatusCode}. Response: {responseBody}");

            var apiResponse = JsonSerializer.Deserialize<Response<DecreaseBranchUsageResult>>(
                responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse == null)
                throw new ApiException("Tenant Billing returned an empty response.");

            if (!apiResponse.Succeeded)
                throw new ApiException("Tenant Billing rejected branch usage decrease.");

            if (apiResponse.Data == null)
                throw new ApiException("Tenant Billing returned empty usage result.");

            return apiResponse.Data;
        }
    }
}
