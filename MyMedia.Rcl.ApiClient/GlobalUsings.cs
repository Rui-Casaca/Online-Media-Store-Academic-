// ===== .NET / Infra =====
global using System.Net;
global using System.Net.Http.Headers;
global using System.Net.Http.Json;
global using System.Text.Json;
global using System.Text.Json.Serialization;
global using System.ComponentModel.DataAnnotations;

// ===== Auth / Security =====
global using System.IdentityModel.Tokens.Jwt;

// ===== Dependency Injection =====
global using Microsoft.Extensions.DependencyInjection;

// ===== External Libraries =====
global using Blazored.LocalStorage;

// ===== MyMedia - ApiClient DTOs =====
global using MyMedia.Rcl.ApiClient.DTO.Shared;
global using MyMedia.Rcl.ApiClient.DTO.Auth;
global using MyMedia.Rcl.ApiClient.DTO.Views;

// ===== MyMedia - ApiClient Enums =====
global using MyMedia.Rcl.ApiClient.Data.Enums;

// ===== MyMedia - ApiClient Services =====
global using MyMedia.Rcl.ApiClient.Services.Core;
global using MyMedia.Rcl.ApiClient.Services.Sessao;
global using MyMedia.Rcl.ApiClient.Services.Carrinho;
global using MyMedia.Rcl.ApiClient.Services.Favoritos;
global using MyMedia.Rcl.ApiClient.Data.Validations;
