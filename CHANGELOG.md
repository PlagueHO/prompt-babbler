# Changelog

All notable changes to the Prompt Babbler project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

- Align the Continuous Delivery workflow with GitVersion `7.0.x` and GitTools Actions `v5.0.0`, using the v6 configuration format for compatibility.

### Changed

- Migrate the AppHost to explicit hosting packages and path-based .NET resources. Use explicit backend rebuilds because the new resource model does not support watch mode yet.
- Align Dependabot with the `dependabot-monthly-v1` maintenance policy.
- Use `RunAsEmulator` for the Cosmos DB vNext emulator in the AppHost and vector-container integration tests.
- Require agents to update changelog entries and related documentation.

### Dependencies

- Update Azure Verified Modules for networking, monitoring, private endpoints, Cosmos DB, Container Apps, and static web app resources.
- Update Aspire to 17.0.2 and Foundry hosting to the matching preview package. Update the Cosmos DB client-options callback for Aspire 17.
- Remove the installed `shadcn` CLI and its unpatched `deepmerge` dependency. Keep the existing UI components.
- Align Vitest and its coverage package at 4.1.12, and override vulnerable `minimatch` versions with 11.0.1.
- Upgrade the documentation site to pinned VitePress 2.0.0-alpha.21 to replace vulnerable Vite 5 dependencies. This is a prerelease.
- Regenerate the root lockfile for Markdown tooling only. Remove stale frontend and documentation dependency graphs.
- Override vulnerable Markdown tooling dependencies with KaTeX 0.18.2 and RE2JS 2.8.7.
- Upgrade the Aspire AppHost SDK, Cosmos DB hosting integration, and testing package to 13.6.0 so `RunAsEmulator` selects the vNext emulator.
- Update the Aspire AppHost SDK and hosting packages to 13.6.5. Pin Microsoft.AspNetCore.DataProtection and Microsoft.Bcl.Cryptography to 10.0.16 to address security advisories.
- Upgrade Microsoft.Extensions.Caching.Memory and Microsoft.Extensions.DependencyInjection.Abstractions to 11.0.0.

## [1.7.2] - 2026-06-06

### Changed

- Update connection strings and package versions
- Refresh BabbleBubbles styles and add `nuget.config`
- Update the frontend component modification checklist

### Dependencies

- Bump `vite`
- Bump the React ecosystem package group in the frontend
- Bump the frontend testing libraries package group
- Bump the Aspire package group
- Bump the frontend ESLint package group
- Bump the Microsoft package group
- Bump `react-router` from 7.15.1 to 7.16.0 in the frontend
- Bump the frontend testing package group

## [1.7.1] - 2026-05-29

### Changed

- Update Dependabot configuration for devcontainers and ecosystems
- Add GitHub PR template and automation scripts
- Enhance manual chunking in Vite build configuration
- Update pnpm workspace configuration

### Fixed

- Fix missing newlines at end of file across multiple files

### Dependencies

- Bump `Microsoft.Agents.AI` and 7 other backend packages
- Bump dotnet SDK in prompt-babbler-service
- Bump `lucide-react` from 1.16.0 to 1.17.0
- Bump devcontainer features: powershell (1.5.1 → 2.0.2), node (1.7.1 → 2.0.0), docker-in-docker

## [1.7.0] - 2026-05-27

### Added

- Redesign the app header theme toggle
- Add dedicated CI workflows for backend and frontend validation

### Changed

- Simplify and standardize middleware logging messages for clearer diagnostics
- Expand the project documentation with CI/CD, MCP server, and testing guidance
- Refresh the Code of Conduct and clean up redundant code structure

### Security

- Add CodeQL analysis workflow configuration

### Dependencies

- Bump frontend Vite, React type definitions, testing, ESLint, React Hook Form, and OpenTelemetry packages
- Bump `Microsoft.Azure.Cosmos` from 3.59.0 to 3.60.0
- Bump `Microsoft.Agents.AI` from 1.5.0 to 1.6.2
- Bump the Aspire package group
- Bump `Microsoft.CognitiveServices.Speech` from 1.49.1 to 1.50.0
- Bump `Microsoft.Extensions.AI.OpenAI` from 10.5.2 to 10.6.0
- Bump `Microsoft.AspNetCore.Authentication.JwtBearer` from 10.0.7 to 10.0.8
- Bump `System.Security.Cryptography.Xml` from 10.0.7 to 10.0.8
- Bump `JsonSchema.Net` from 9.2.0 to 9.2.1
- Bump `coverlet.collector` and related test dependencies
- Bump `actions/checkout` from 4 to 6

## [1.6.0] - 2026-05-18

### Added

- Add new API client library for babble management operations

### Changed

- Enhance backend status UI with improved display
- Add unit test project for CLI tools
- Rename documentation files to lowercase for consistency
- Update ApiClient and CLI tools project paths in Dockerfile and solution references

### Fixed

- Fix broken documentation links caused by the lowercase file rename across index.md, getting-started.md, and user-guide.md

## [1.5.0] - 2026-05-17

### Added

- Add babble import and export support
- Add babble upsert support and CLI tooling

### Changed

- Refresh the settings page layout, loading screen, header, and page layout components
- Refactor the API client and update testing documentation
- Improve the Docker build to include the missing ApiClient project copy

### Fixed

- Fix the search flow for multi-word keywords and replace the modal search UI with an inline search bar
- Resolve the build failure introduced in the release branch

### Dependencies

- Bump frontend Vite, Tailwind, React, TypeScript ESLint, testing, and protobuf-related packages
- Bump `Microsoft.Extensions.AI.OpenAI` from 10.5.1 to 10.5.2
- Bump `ModelContextProtocol.AspNetCore` from 1.2.0 to 1.3.0
- Bump `fast-uri` from 3.1.0 to 3.1.2 in the frontend
- Bump `actions/upload-pages-artifact`

## [1.4.2] - 2026-05-10

### Fixed

- Improve WebSocket error handling in smoke tests

## [1.4.1] - 2026-05-10

### Fixed

- Improve health check error handling

## [1.4.0] - 2026-05-10

### Added

- Add optional custom frontend domain validation to smoke tests when a custom domain is configured

### Changed

- Enhance deployment and smoke-test workflows to pass custom domain configuration through CI/CD
- Refactor smoke test header handling with a shared helper for clearer authenticated request setup

## [1.3.1] - 2026-05-10

### Added

- Add Speech region environment variable for the API container app to enable production transcription session startup

## [1.3.0] - 2026-05-10

### Added

- Add a reusable `usePageTitle` hook and apply it across app pages for consistent document titles

### Changed

- Update MCP server configuration structure and documentation for local development setup

## [1.2.0] - 2026-05-10

### Added

- Prompt Babbler agent orchestration and Foundry runner support
- MCP agent tools for orchestration and execution
- Additional unit tests for agent orchestration and tools
- New application favicon assets

### Changed

- Refresh release-planning and validation artifacts
- Remove legacy Speckit prompts, agents, and templates
- Update deployment and documentation assets

## [1.1.2] - 2026-05-09

### Fixed

- Allow MCP health and liveness endpoints when access code protection is enabled
- Add MCP middleware unit tests for allowlisted and protected endpoint behavior

## [1.1.1] - 2026-05-09

### Fixed

- Normalize container image references in infrastructure and workflows

## [1.1.0] - 2026-05-09

### Added

- Add MCP Server with API client and health checks
- Add audio file upload and transcription
- Add semantic search with embeddings and vector search
- Add built-in prompt template creation scripts
- Add babble tag editing and colored tag display enhancements
- Add AI Coding Tool application description template
- Add Cosmos vector container initialization service
- Add issue templates for bug reports, chores, and feature requests

### Changed

- Redesign template listing with pagination, filter and sort controls, and babbles-style UX
- Redesign prompt template selection with a searchable, filterable template browser
- Update prompt generation to use POST requests
- Update prompt template terminology and structure
- Update template hashes and vector data types
- Add retry logic for Cosmos DB upserts
- Normalize container image references in workflows
- Update environment name length and add extensions
- Clean up code structure and change tracking artifacts
- Add new images and update Bicep configuration

### Documentation

- Update documentation to reflect Foundry Models
- Update README badge links and descriptions
- Expand authentication, MCP server, API, quickstart, and user guide documentation
- Update agent and Copilot guidance

### Infrastructure

- Add Cosmos DB vector container infrastructure and model deployment configuration
- Update CI/CD, smoke test, and production deployment workflows for API and MCP server releases

### Dependencies

- Bump `TypeScript` from 5.9.3 to 6.0.3 in frontend
- Bump frontend ESLint packages
- Bump frontend testing packages and `jsdom`
- Bump `lucide-react` in frontend
- Bump frontend OpenTelemetry packages
- Bump `Microsoft.Azure.Cosmos` from 3.58.0 to 3.59.0
- Bump `Microsoft.Extensions.AI.OpenAI` from 10.5.0 to 10.5.1
- Bump `Microsoft.Extensions.Http.Resilience` from 10.4.0 to 10.5.0
- Bump `Microsoft.Extensions.ServiceDiscovery` from 10.4.0 to 10.5.0
- Bump `Microsoft.Identity.Web` from 4.7.0 to 4.9.0
- Bump `System.Security.Cryptography.Xml` from 10.0.6 to 10.0.7
- Bump `MSTest.Sdk` and `MSTest.TestFramework`
- Bump GitHub Actions workflow dependencies

## [1.0.1] - 2026-04-25

### Changed

- Refactor AI-related components and dependencies
- Update Aspire and Playwright CLI documentation

### Dependencies

- Bump `@opentelemetry/context-zone` in frontend
- Bump `markdownlint-cli2` from 0.22.0 to 0.22.1
- Bump `react-hook-form` in frontend
- Bump `vite` in frontend
- Bump Tailwind group packages in frontend
- Bump testing group packages in frontend
- Bump `OpenTelemetry.Instrumentation.AspNetCore` and related packages
- Bump `Microsoft.AspNetCore.Mvc.Testing` from 10.0.6 to 10.0.7
- Bump `Microsoft.Extensions.Caching.Memory` from 10.0.6 to 10.0.7
- Bump `Aspire.Hosting.Testing` from 13.2.2 to 13.2.4

## [1.0.0] - 2026-04-25

### Added

- Initial project scaffold with .NET 10 backend and React 19 frontend
- Speech-to-text transcription via Azure AI Speech Service with WebSocket streaming
- Prompt generation via Azure OpenAI LLM with streaming (SSE)
- LLM settings management (endpoint, API key, deployments)
- Babble management (create, read, update, delete) with localStorage
- Template management with built-in and custom templates
- Aspire AppHost orchestration
- CI/CD pipeline with GitHub Actions
