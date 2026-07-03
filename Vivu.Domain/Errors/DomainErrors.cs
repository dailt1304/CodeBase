using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vivu.Domain.Shared;

namespace Vivu.Domain.Errors
{
    public static class DomainErrors
    {
        public static class User
        {
            public static readonly Error NotFound = new(
                "User.NotFound",
                "User was not found.");

            public static Error NotFoundById(Guid id) => new(
                "User.NotFound",
                $"User with ID '{id}' was not found.");

            public static Error NotFoundByEmail(string email) => new(
                "User.NotFound",
                $"User with email '{email}' was not found.");

            public static readonly Error EmailAlreadyExists = new(
                "User.EmailAlreadyExists",
                "Email has already been registered.");

            public static readonly Error WrongPassword = new(
                "User.WrongPassword",
                "Email or password is incorrect.");

            public static readonly Error Banned = new(
                "User.Banned",
                "User account has been banned.");

            public static readonly Error EmailNotVerified = new(
                "User.EmailNotVerified",
                "Email has not been verified.");

            public static readonly Error InvalidRefreshToken = new(
                "User.InvalidRefreshToken",
                "Refresh token is invalid or expired.");
        }

        public static class Role
        {
            public static readonly Error NotFound = new(
                "Roles.NotFound",
                "Role was not found.");
            public static Error NotFoundByRole(string roleName) => new(
                "Role.NotFound",
                $"Role name '{roleName}' was not found.");
        }

        public static class Auth
        {
            public static readonly Error InvalidCredentials = new(
                "Auth.InvalidCredentials",
                "Invalid email or password.");

            public static readonly Error InvalidToken = new(
                "Auth.InvalidToken",
                "Token is invalid or expired.");

            public static readonly Error OtpExpired = new(
                "Auth.OtpExpired",
                "OTP code has expired.");

            public static readonly Error OtpInvalid = new(
                "Auth.OtpInvalid",
                "Invalid OTP code.");

            public static readonly Error OtpAlreadyUsed = new(
                "Auth.OtpAlreadyUsed",
                "OTP code has already been used.");

            public static readonly Error EmailAlreadyVerified = new(
                "Auth.EmailAlreadyVerified",
                "Email has already been verified.");

            public static readonly Error TooManyOtpRequests = new(
                "Auth.TooManyOtpRequests",
                "Too many OTP requests. Please try again later.");

            public static readonly Error TooManyOtpVerifyAttempts = new(
                "Auth.TooManyOtpVerifyAttempts",
                "Too many failed attempts. Please request a new OTP.");
        }
    }

}
