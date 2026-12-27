// -----------------------------------------------------------------------
// <copyright file="RunLocalOnlyAttribute.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using ModularPipelines.Attributes;
using ModularPipelines.Context;
using ModularPipelines.GitHub;

namespace TedToolkit.ModularPipelines.Attributes;

/// <summary>
/// Only run on locally.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class RunLocalOnlyAttribute : MandatoryRunConditionAttribute
{
    /// <inheritdoc />
    public override Task<bool> Condition(IPipelineHookContext pipelineContext)
    {
        ArgumentNullException.ThrowIfNull(pipelineContext);
        return Task.FromResult(!pipelineContext.GetService<IGitHubEnvironmentVariables>().CI);
    }
}