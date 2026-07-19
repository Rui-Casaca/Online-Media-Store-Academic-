// ===== System =====
global using System.ComponentModel.DataAnnotations;
global using System.ComponentModel.DataAnnotations.Schema;
global using System.IdentityModel.Tokens.Jwt;
global using System.Security.Claims;
global using System.Text;
global using System.Text.Json.Serialization;

// ===== ASP.NET Core / MVC / Auth =====
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using Microsoft.AspNetCore.Mvc;

// ===== Entity Framework =====
global using Microsoft.EntityFrameworkCore;

// ===== Tokens / Security =====
global using Microsoft.IdentityModel.Tokens;

// ===== MyMedia - Data =====
global using MyMedia.Api.Data;
global using MyMedia.Api.Data.Entities;
global using MyMedia.Api.Data.Enums;
global using MyMedia.Api.Data.Helpers;

// ===== MyMedia - DTOs =====
global using MyMedia.Api.DTO.Shared;
global using MyMedia.Api.DTO.Requests;
global using MyMedia.Api.DTO.Responses;
global using MyMedia.Api.DTO.Views;
// ===== MyMedia - Repositories =====
global using MyMedia.Api.Repositories.Interfaces;
