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

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public TenantBillingClient(
            HttpClient httpClient,
            ICurrentUserService currentUserService)
        {
            _httpClient = httpClient;
            _currentUserService = currentUserService;
        }

        public async Task<Result<IncreaseBranchUsageResult>> IncreaseBranchUsageAsync(
            IncreaseBranchUsageRequest request,
            CancellationToken cancellationToken)
        {
            var accessToken = _currentUserService.AccessToken;

            if (string.IsNullOrWhiteSpace(accessToken))
                return Result<IncreaseBranchUsageResult>.Failure("Access token is missing.");

            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/tenants/usage/increase-branch");

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            httpRequest.Content = JsonContent.Create(request);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

                var apiResponse = DeserializeResponse<IncreaseBranchUsageResult>(responseBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errors = ExtractErrors(
                        apiResponse,
                        $"Tenant Billing request failed. StatusCode: {(int)response.StatusCode}.");

                    return Result<IncreaseBranchUsageResult>.Failure(errors);
                }

                if (apiResponse == null)
                    return Result<IncreaseBranchUsageResult>.Failure("Tenant Billing returned an empty response.");

                if (!apiResponse.Succeeded)
                {
                    var errors = ExtractErrors(
                        apiResponse,
                        "Tenant Billing rejected branch usage increase.");

                    return Result<IncreaseBranchUsageResult>.Failure(errors);
                }

                if (apiResponse.Data == null)
                    return Result<IncreaseBranchUsageResult>.Failure("Tenant Billing returned empty usage result.");

                return Result<IncreaseBranchUsageResult>.Success(apiResponse.Data);
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return Result<IncreaseBranchUsageResult>.Failure("Tenant Billing request timed out.");
            }
            catch (HttpRequestException ex)
            {
                return Result<IncreaseBranchUsageResult>.Failure(
                    $"Tenant Billing service is unavailable: {ex.Message}");
            }
            catch (JsonException)
            {
                return Result<IncreaseBranchUsageResult>.Failure(
                    "Tenant Billing returned an invalid response.");
            }
        }

        public async Task<Result<DecreaseBranchUsageResult>> DecreaseBranchUsageAsync(
            DecreaseBranchUsageRequest request,
            CancellationToken cancellationToken)
        {
            var accessToken = _currentUserService.AccessToken;

            if (string.IsNullOrWhiteSpace(accessToken))
                return Result<DecreaseBranchUsageResult>.Failure("Access token is missing.");

            using var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/tenants/usage/decrease-branch");

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            httpRequest.Content = JsonContent.Create(request);

            try
            {
                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

                var apiResponse = DeserializeResponse<DecreaseBranchUsageResult>(responseBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errors = ExtractErrors(
                        apiResponse,
                        $"Tenant Billing request failed. StatusCode: {(int)response.StatusCode}.");

                    return Result<DecreaseBranchUsageResult>.Failure(errors);
                }

                if (apiResponse == null)
                    return Result<DecreaseBranchUsageResult>.Failure("Tenant Billing returned an empty response.");

                if (!apiResponse.Succeeded)
                {
                    var errors = ExtractErrors(
                        apiResponse,
                        "Tenant Billing rejected branch usage decrease.");

                    return Result<DecreaseBranchUsageResult>.Failure(errors);
                }

                if (apiResponse.Data == null)
                    return Result<DecreaseBranchUsageResult>.Failure("Tenant Billing returned empty usage result.");

                return Result<DecreaseBranchUsageResult>.Success(apiResponse.Data);
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return Result<DecreaseBranchUsageResult>.Failure("Tenant Billing request timed out.");
            }
            catch (HttpRequestException ex)
            {
                return Result<DecreaseBranchUsageResult>.Failure(
                    $"Tenant Billing service is unavailable: {ex.Message}");
            }
            catch (JsonException)
            {
                return Result<DecreaseBranchUsageResult>.Failure(
                    "Tenant Billing returned an invalid response.");
            }
        }

        private static Response<T>? DeserializeResponse<T>(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            return JsonSerializer.Deserialize<Response<T>>(
                responseBody,
                JsonOptions);
        }

        private static string[] ExtractErrors<T>(
            Response<T>? response,
            string fallbackMessage)
        {
            if (response?.Errors != null && response.Errors.Any())
                return response.Errors.ToArray();

            if (!string.IsNullOrWhiteSpace(response?.Message))
                return new[] { response.Message };

            return new[] { fallbackMessage };
        }
    }
}
