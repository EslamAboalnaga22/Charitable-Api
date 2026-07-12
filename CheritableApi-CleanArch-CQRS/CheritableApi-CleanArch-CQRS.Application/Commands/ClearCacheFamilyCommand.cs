using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Request;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public record ClearCacheFamilyCommand(int Id) : IRequest<bool>;

    public class ClearCacheFamilyHandler(HybridCache hybridCache) : IRequestHandler<ClearCacheFamilyCommand, bool>
    {
        private readonly HybridCache hybridCache = hybridCache;

        public async Task<bool> Handle(ClearCacheFamilyCommand request, CancellationToken cancellationToken)
        {
            //var cacheKey = $"Family_{request.Id}";
            var tagName = $"family";

            //await hybridCache.RemoveAsync(cacheKey, cancellationToken);
            await hybridCache.RemoveByTagAsync(tagName, cancellationToken);

            return true;
        }
    }
}
