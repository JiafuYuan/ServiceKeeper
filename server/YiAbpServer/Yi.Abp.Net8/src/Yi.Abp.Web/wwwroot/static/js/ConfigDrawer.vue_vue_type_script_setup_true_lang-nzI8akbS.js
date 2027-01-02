var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as Ne, v as C, q as u, J as De, r as N, j as Se, o as i, h as o, i as v, f as c, b as z, e as oe, g as d, c as m, Q as F, R as Y, U as w, V as f, w as Z, S as ee, a5 as ze, aT as Fe, aP as L, aA as _, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { u as ue, __tla as __tla_1 } from "./hooks-CTm_qQ5H.js";
import { g as Oe, a as ce, r as Te, v as Je, s as Ve, __tla as __tla_2 } from "./config-DFZwm2OB.js";
import { r as ve, __tla as __tla_3 } from "./service-D51CG3Ye.js";
import Ee, { __tla as __tla_4 } from "./ConfigDiffDialog-Db7RH2cR.js";
let ha;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Me, Le, je, Ae, Ie, Ke, Ue, We, qe, Qe, He, Ge, Xe, Ye, Ze, ea, aa, ta, la, sa, ia, ra, na, oa, ua, ca, va;
  Me = {
    class: "flex h-full gap-4 overflow-hidden"
  };
  Le = {
    class: "w-[340px] shrink-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  je = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between gap-2"
  };
  Ae = [
    "title"
  ];
  Ie = {
    class: "px-3 py-1.5 bg-white dark:bg-gray-900 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center gap-1 text-xs"
  };
  Ke = c("span", {
    class: "text-gray-400"
  }, "/", -1);
  Ue = {
    class: "flex-1 overflow-auto p-1.5"
  };
  We = {
    key: 1,
    class: "py-12 text-center text-xs text-gray-400"
  };
  qe = {
    key: 2,
    class: "flex flex-col gap-0.5"
  };
  Qe = [
    "onClick"
  ];
  He = {
    class: "flex items-center gap-1.5 min-w-0 flex-1"
  };
  Ge = [
    "title"
  ];
  Xe = {
    class: "flex items-center gap-1 shrink-0"
  };
  Ye = {
    key: 3,
    class: "text-[11px] text-gray-400 w-[52px] text-right"
  };
  Ze = {
    class: "flex-1 min-w-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  ea = {
    key: 0,
    class: "flex-1 flex flex-col items-center justify-center text-gray-400 gap-2 p-6"
  };
  aa = c("div", {
    class: "text-sm text-gray-500"
  }, "\u8BF7\u4ECE\u5DE6\u4FA7\u9009\u62E9\u8981\u67E5\u770B\u6216\u7F16\u8F91\u7684\u914D\u7F6E\u6587\u4EF6", -1);
  ta = c("div", {
    class: "text-xs text-gray-400"
  }, " \u652F\u6301 .json \u5F3A\u5236\u8BED\u6CD5\u6821\u9A8C\u3001\u4FDD\u5B58\u524D\u81EA\u52A8\u751F\u6210\u65F6\u95F4\u6233 .bak \u5907\u4EFD\u4E0E\u539F\u5B50\u5B89\u5168\u843D\u76D8\uFF1B.bak \u6587\u4EF6\u4EC5\u53EA\u8BFB\u9884\u89C8 ", -1);
  la = [
    aa,
    ta
  ];
  sa = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center justify-between gap-2"
  };
  ia = {
    class: "flex flex-wrap items-center gap-2 min-w-0"
  };
  ra = {
    class: "font-mono text-xs font-semibold truncate"
  };
  na = {
    class: "text-xs text-gray-400"
  };
  oa = {
    class: "flex flex-wrap items-center gap-2"
  };
  ua = [
    "readonly"
  ];
  ca = {
    class: "px-3 py-1.5 bg-gray-50 dark:bg-gray-800 border-t border-gray-200 dark:border-gray-700 flex items-center justify-between text-[11px] text-gray-500"
  };
  va = {
    class: "font-mono"
  };
  ha = Ne({
    __name: "ConfigDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible",
      "restarted"
    ],
    setup(de, { emit: fe }) {
      const r = de, j = fe, ae = C({
        get: () => r.visible,
        set: (e) => j("update:visible", e)
      }), O = u(false), A = u(false), T = u(false), I = u(false), P = u(""), h = u(null), D = u(""), t = u(null), p = u(""), $ = u(""), b = u(""), B = u(""), y = u(""), g = u(""), K = u(false), S = u(false), U = u("new"), W = u(""), q = u(""), Q = u(""), H = u(""), pe = C(() => {
        var _a;
        return ((_a = r.service) == null ? void 0 : _a.deployMode) === "WebDirectory";
      }), J = C(() => {
        var _a;
        if (!t.value || t.value.isBackupFile || G(t.value.fileName) || !h.value) return "";
        const e = `${t.value.relativePath}.new`.toLowerCase();
        return ((_a = h.value.items.find((l) => !l.isDirectory && l.relativePath.toLowerCase() === e)) == null ? void 0 : _a.relativePath) || "";
      }), V = C(() => {
        var _a, _b, _c, _d;
        return ((_a = t.value) == null ? void 0 : _a.isBackupFile) ? t.value.relativePath : b.value ? b.value : ((_d = (_c = (_b = t.value) == null ? void 0 : _b.backups) == null ? void 0 : _c[0]) == null ? void 0 : _d.relativePath) || "";
      }), E = C(() => t.value && !t.value.isBackupFile ? t.value.relativePath : B.value), te = C(() => t.value !== null && !t.value.isReadOnly && p.value !== $.value), ye = C(() => {
        if (!P.value) return [];
        const e = P.value.split("/").filter(Boolean);
        return e.map((a, l) => ({
          name: a,
          path: e.slice(0, l + 1).join("/")
        }));
      });
      function G(e) {
        return !!(e && e.toLowerCase().endsWith(".new"));
      }
      function le(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function M(e, a) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || a;
      }
      function x(e = "") {
        return __async(this, null, function* () {
          if (r.service) {
            O.value = true, D.value = "";
            try {
              const a = yield Oe(r.service.id, e);
              h.value = a.data, P.value = a.data.currentSubPath;
            } catch (a) {
              h.value = null, D.value = M(a, "\u52A0\u8F7D\u5DE5\u4F5C\u76EE\u5F55\u5931\u8D25");
            } finally {
              O.value = false;
            }
          }
        });
      }
      function R(e, a = false, l = false) {
        return __async(this, null, function* () {
          var _a;
          if (r.service) {
            if (te.value && !l) try {
              yield L.confirm("\u5F53\u524D\u6587\u4EF6\u5B58\u5728\u672A\u4FDD\u5B58\u4FEE\u6539\uFF0C\u5207\u6362\u6587\u4EF6\u5C06\u4E22\u5F03\u672A\u4FDD\u5B58\u5185\u5BB9\uFF0C\u662F\u5426\u7EE7\u7EED\uFF1F", "\u672A\u4FDD\u5B58\u63D0\u9192", {
                confirmButtonText: "\u653E\u5F03\u4FEE\u6539\u5E76\u5207\u6362",
                cancelButtonText: "\u53D6\u6D88",
                type: "warning"
              });
            } catch (e2) {
              b.value = ((_a = t.value) == null ? void 0 : _a.isBackupFile) ? t.value.relativePath : "";
              return;
            }
            A.value = true, y.value = "", g.value = "";
            try {
              const n = yield ce(r.service.id, e);
              t.value = n.data, p.value = n.data.content, $.value = n.data.content, n.data.isBackupFile ? a || (b.value = n.data.relativePath) : (B.value = n.data.relativePath, b.value = "");
            } catch (e2) {
            } finally {
              A.value = false;
            }
          }
        });
      }
      function ge(e) {
        if (e.isDirectory) {
          x(e.relativePath);
          return;
        }
        if (!e.isEditable && !e.isBackupFile) {
          _("\u8BE5\u6587\u4EF6\u4E3A\u4E8C\u8FDB\u5236\u6587\u4EF6\u6216\u8D85\u8FC7 2 MB \u4E0A\u9650\uFF0C\u4E0D\u652F\u6301\u5728\u7EBF\u67E5\u770B\u7F16\u8F91\u3002", {
            type: "warning"
          });
          return;
        }
        R(e.relativePath);
      }
      function he(e) {
        if (!e) {
          B.value && R(B.value, true);
          return;
        }
        R(e, true);
      }
      function se() {
        !t.value || !J.value || (U.value = "new", W.value = t.value.relativePath, q.value = J.value, Q.value = t.value.relativePath, H.value = "", S.value = true);
      }
      function me(e) {
        const a = E.value, l = V.value;
        if (!a || !l) {
          _("\u8BF7\u5148\u9009\u62E9\u4E00\u4E2A\u5386\u53F2 .bak \u5907\u4EFD\u6587\u4EF6", {
            type: "warning"
          });
          return;
        }
        U.value = "backup", W.value = l, q.value = a, Q.value = a, H.value = l, S.value = true;
      }
      function ke(e) {
        !t.value || t.value.isReadOnly || (p.value = e, y.value = "", g.value = "\u5DF2\u5C06 .new \u65B0\u7248\u5185\u5BB9\u8F7D\u5165\u7F16\u8F91\u8349\u7A3F\uFF08\u5C1A\u672A\u843D\u76D8\uFF09\uFF0C\u8BF7\u68C0\u67E5\u65E0\u8BEF\u540E\u70B9\u51FB\u300C\u4FDD\u5B58\u914D\u7F6E\u300D\u3002", _("\u5DF2\u8F7D\u5165\u65B0\u7248\u5185\u5BB9\u5230\u7F16\u8F91\u5668\u8349\u7A3F\uFF0C\u786E\u8BA4\u540E\u8BF7\u70B9\u51FB\u4FDD\u5B58", {
          type: "info"
        }));
      }
      function be(e, a, l) {
        return __async(this, null, function* () {
          if (!r.service || pe.value || !a || !l) {
            _(e, {
              type: "success"
            });
            return;
          }
          try {
            yield L.confirm(`${e}\uFF0C\u662F\u5426\u7ACB\u5373\u91CD\u542F\u670D\u52A1\u300C${r.service.serviceName}\u300D\u4F7F\u5176\u751F\u6548\uFF1F`, "\u914D\u7F6E\u5DF2\u66F4\u65B0", {
              confirmButtonText: "\u7ACB\u5373\u91CD\u542F",
              cancelButtonText: "\u7A0D\u540E\u624B\u52A8\u91CD\u542F",
              type: "success"
            });
            try {
              const n = yield ve(r.service.id);
              _(n.data.message || "\u670D\u52A1\u91CD\u542F\u5B8C\u6210", {
                type: n.data.isSuccess ? "success" : "error"
              }), j("restarted", r.service.id);
            } catch (e2) {
            }
          } catch (e2) {
          }
        });
      }
      function ie(e) {
        return __async(this, null, function* () {
          const a = e.newBackupRelativePath ? `\uFF0C\u8FD8\u539F\u524D\u5DF2\u81EA\u52A8\u5907\u4EFD\u5F53\u524D\u73B0\u7F51\u81F3 ${e.newBackupRelativePath}` : "";
          $.value = p.value, yield x(P.value), yield R(e.targetRelativePath, true, true), b.value = "", y.value = "", g.value = `\u5DF2\u4ECE ${e.restoredFromBackup} \u8FD8\u539F ${e.targetRelativePath}${a}`, yield be(`\u5DF2\u4ECE\u5386\u53F2\u5907\u4EFD\u8FD8\u539F\u914D\u7F6E${a}`, e.serviceIsRunning, e.suggestRestart);
        });
      }
      function xe() {
        return __async(this, null, function* () {
          const e = E.value, a = V.value;
          if (!r.service || !e || !a) {
            _("\u8BF7\u5148\u9009\u62E9\u8981\u8FD8\u539F\u7684\u5386\u53F2 .bak \u5907\u4EFD", {
              type: "warning"
            });
            return;
          }
          try {
            yield L.confirm(`\u786E\u5B9A\u5C06\u300C${e}\u300D\u4E00\u952E\u8FD8\u539F\u4E3A\u5907\u4EFD\u300C${a}\u300D\u5417\uFF1F\u8FD8\u539F\u524D\u7CFB\u7EDF\u4F1A\u81EA\u52A8\u4E3A\u5F53\u524D\u73B0\u7F51\u914D\u7F6E\u751F\u6210\u65B0\u7684\u65F6\u95F4\u6233 .bak \u5907\u4EFD\u3002`, "\u786E\u8BA4\u4E00\u952E\u8FD8\u539F\u5907\u4EFD", {
              confirmButtonText: "\u786E\u8BA4\u8FD8\u539F",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e2) {
            return;
          }
          K.value = true;
          try {
            const l = yield Te(r.service.id, {
              targetRelativePath: e,
              backupRelativePath: a
            });
            yield ie(l.data);
          } catch (l) {
            y.value = M(l, "\u8FD8\u539F\u5386\u53F2\u5907\u4EFD\u5931\u8D25");
          } finally {
            K.value = false;
          }
        });
      }
      function we() {
        return __async(this, null, function* () {
          var _a;
          if (!(!r.service || !t.value)) {
            I.value = true, y.value = "", g.value = "";
            try {
              const e = yield Je(r.service.id, p.value);
              if (e.data.isValid) g.value = "JSON \u8BED\u6CD5\u6821\u9A8C\u901A\u8FC7\u3002";
              else {
                const a = e.data.lineNumber ? `\u7B2C ${e.data.lineNumber} \u884C\uFF0C\u7B2C ${(_a = e.data.bytePositionInLine) != null ? _a : 0} \u5B57\u8282` : "\u8BED\u6CD5\u9519\u8BEF";
                y.value = `JSON \u6821\u9A8C\u5931\u8D25\uFF08${a}\uFF09\uFF1A${e.data.errorMessage || "\u683C\u5F0F\u4E0D\u5408\u6CD5"}`;
              }
            } catch (e) {
              y.value = M(e, "JSON \u6821\u9A8C\u8BF7\u6C42\u5931\u8D25");
            } finally {
              I.value = false;
            }
          }
        });
      }
      function _e() {
        y.value = "", g.value = "";
        try {
          const e = JSON.parse(p.value);
          p.value = JSON.stringify(e, null, 2), g.value = "\u5DF2\u683C\u5F0F\u5316 JSON\u3002";
        } catch (e) {
          y.value = `\u65E0\u6CD5\u683C\u5F0F\u5316\uFF08\u8BF7\u5148\u4FEE\u590D JSON \u8BED\u6CD5\u9519\u8BEF\uFF0C\u542B\u6CE8\u91CA\u7684 JSON \u8BF7\u624B\u52A8\u8C03\u6574\uFF09\uFF1A${(e == null ? void 0 : e.message) || ""}`;
        }
      }
      function re() {
        return __async(this, null, function* () {
          if (!(!r.service || !t.value || t.value.isReadOnly)) {
            T.value = true, y.value = "", g.value = "";
            try {
              const a = (yield Ve(r.service.id, {
                relativePath: t.value.relativePath,
                content: p.value
              })).data;
              if ($.value = p.value, g.value = a.backupRelativePath ? `\u914D\u7F6E\u5DF2\u4FDD\u5B58\u5E76\u751F\u6210\u5907\u4EFD\uFF1A${a.backupRelativePath}` : "\u914D\u7F6E\u5DF2\u4FDD\u5B58\u3002", yield Promise.all([
                x(P.value),
                Pe(t.value.relativePath)
              ]), a.serviceIsRunning && a.suggestRestart) {
                const l = a.backupRelativePath ? `\u5E76\u751F\u6210\u5907\u4EFD ${a.backupRelativePath}` : "";
                try {
                  yield L.confirm(`\u914D\u7F6E\u5DF2\u4FDD\u5B58${l}\uFF0C\u662F\u5426\u7ACB\u5373\u91CD\u542F\u670D\u52A1\u300C${r.service.serviceName}\u300D\u4F7F\u5176\u751F\u6548\uFF1F`, "\u914D\u7F6E\u5DF2\u4FDD\u5B58", {
                    confirmButtonText: "\u7ACB\u5373\u91CD\u542F",
                    cancelButtonText: "\u7A0D\u540E\u624B\u52A8\u91CD\u542F",
                    type: "success"
                  });
                  try {
                    const n = yield ve(r.service.id);
                    _(n.data.message || "\u670D\u52A1\u91CD\u542F\u5B8C\u6210", {
                      type: n.data.isSuccess ? "success" : "error"
                    }), j("restarted", r.service.id);
                  } catch (e) {
                  }
                } catch (e) {
                }
              } else {
                const l = a.backupRelativePath ? `\uFF0C\u5DF2\u81EA\u52A8\u5907\u4EFD\u81F3 ${a.backupRelativePath}` : "";
                _(`\u914D\u7F6E\u5DF2\u4FDD\u5B58${l}`, {
                  type: "success"
                });
              }
            } catch (e) {
              y.value = M(e, "\u4FDD\u5B58\u914D\u7F6E\u6587\u4EF6\u5931\u8D25");
            } finally {
              T.value = false;
            }
          }
        });
      }
      function Pe(e) {
        return __async(this, null, function* () {
          if (r.service) try {
            const a = yield ce(r.service.id, e);
            t.value = a.data, $.value = a.data.content, p.value = a.data.content;
          } catch (e2) {
          }
        });
      }
      function Be(e) {
        var _a;
        if (e.key === "Tab" && !((_a = t.value) == null ? void 0 : _a.isReadOnly)) {
          e.preventDefault();
          const a = e.target, l = a.selectionStart, n = a.selectionEnd;
          p.value = p.value.substring(0, l) + "  " + p.value.substring(n), requestAnimationFrame(() => {
            a.selectionStart = a.selectionEnd = l + 2;
          });
        } else (e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "s" && (e.preventDefault(), !T.value && t.value && !t.value.isReadOnly && re());
      }
      return De(() => {
        var _a, _b;
        return [
          r.visible,
          (_a = r.service) == null ? void 0 : _a.id,
          (_b = r.service) == null ? void 0 : _b.initialFilePath
        ];
      }, (_0) => __async(this, [_0], function* ([e, a, l]) {
        var _a;
        if (e && a) if (P.value = "", h.value = null, D.value = "", t.value = null, p.value = "", $.value = "", b.value = "", B.value = "", y.value = "", g.value = "", S.value = false, l) {
          const n = l.replace(/\\/g, "/").replace(/^\/+/, ""), k = n.lastIndexOf("/"), X = k > 0 ? n.slice(0, k) : "";
          yield x(X), yield R(n), ((_a = r.service) == null ? void 0 : _a.autoDiffNew) && J.value && se();
        } else yield x("");
      })), (e, a) => {
        var _a, _b;
        const l = N("el-button"), n = N("el-alert"), k = N("el-tag"), X = N("el-option"), Ce = N("el-select"), $e = N("el-drawer"), ne = Se("loading");
        return i(), o($e, {
          modelValue: ae.value,
          "onUpdate:modelValue": a[9] || (a[9] = (s) => ae.value = s),
          title: `\u914D\u7F6E\u7BA1\u7406 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "84%",
          "destroy-on-close": ""
        }, {
          default: v(() => {
            var _a2, _b2, _c;
            return [
              c("div", Me, [
                c("div", Le, [
                  c("div", je, [
                    c("div", {
                      class: "text-xs font-medium truncate",
                      title: (_a2 = h.value) == null ? void 0 : _a2.workDirectory
                    }, " \u5DE5\u4F5C\u76EE\u5F55\u6587\u4EF6\u6811 ", 8, Ae),
                    z(l, {
                      size: "small",
                      link: "",
                      type: "primary",
                      icon: oe(ue)("ep:refresh"),
                      loading: O.value,
                      onClick: a[0] || (a[0] = (s) => x(P.value))
                    }, {
                      default: v(() => [
                        d(" \u5237\u65B0 ")
                      ]),
                      _: 1
                    }, 8, [
                      "icon",
                      "loading"
                    ])
                  ]),
                  c("div", Ie, [
                    z(l, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: a[1] || (a[1] = (s) => x(""))
                    }, {
                      default: v(() => [
                        d(" \u6839\u76EE\u5F55 ")
                      ]),
                      _: 1
                    }),
                    (i(true), m(F, null, Y(ye.value, (s) => (i(), m(F, {
                      key: s.path
                    }, [
                      Ke,
                      z(l, {
                        link: "",
                        type: "primary",
                        size: "small",
                        onClick: (Re) => x(s.path)
                      }, {
                        default: v(() => [
                          d(w(s.name), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "onClick"
                      ])
                    ], 64))), 128))
                  ]),
                  ((_b2 = h.value) == null ? void 0 : _b2.isTruncated) ? (i(), o(n, {
                    key: 0,
                    type: "warning",
                    "show-icon": "",
                    closable: false,
                    title: `\u5F53\u524D\u76EE\u5F55\u8D85\u8FC7 ${h.value.maxEntries} \u9879\uFF0C\u4EC5\u663E\u793A\u524D ${h.value.maxEntries} \u9879`
                  }, null, 8, [
                    "title"
                  ])) : f("", true),
                  Z((i(), m("div", Ue, [
                    D.value ? (i(), o(n, {
                      key: 0,
                      type: "error",
                      "show-icon": "",
                      closable: false,
                      title: D.value
                    }, null, 8, [
                      "title"
                    ])) : h.value && h.value.items.length === 0 ? (i(), m("div", We, " \u5F53\u524D\u76EE\u5F55\u4E3A\u7A7A ")) : (i(), m("div", qe, [
                      (i(true), m(F, null, Y(((_c = h.value) == null ? void 0 : _c.items) || [], (s) => {
                        var _a3;
                        return i(), m("div", {
                          key: s.relativePath,
                          class: ee([
                            "flex items-center justify-between gap-2 px-2 py-1.5 rounded cursor-pointer text-xs transition-colors",
                            [
                              ((_a3 = t.value) == null ? void 0 : _a3.relativePath) === s.relativePath ? "bg-blue-50 dark:bg-blue-900/40 text-blue-600 font-medium" : "hover:bg-gray-100 dark:hover:bg-gray-800"
                            ]
                          ]),
                          onClick: (Re) => ge(s)
                        }, [
                          c("div", He, [
                            (i(), o(ze(oe(ue)(s.isDirectory ? "ri:folder-3-line" : s.isBackupFile ? "ri:history-line" : "ri:file-code-line")), {
                              class: ee([
                                "shrink-0 text-sm",
                                s.isDirectory ? "text-amber-500" : s.isBackupFile ? "text-orange-400" : "text-blue-500"
                              ])
                            }, null, 8, [
                              "class"
                            ])),
                            c("span", {
                              class: "truncate",
                              title: s.name
                            }, w(s.name), 9, Ge)
                          ]),
                          c("div", Xe, [
                            s.isPreserved ? (i(), o(k, {
                              key: 0,
                              size: "small",
                              type: "success",
                              effect: "light"
                            }, {
                              default: v(() => [
                                d(" \u5347\u7EA7\u4FDD\u7559 ")
                              ]),
                              _: 1
                            })) : f("", true),
                            !s.isDirectory && G(s.name) ? (i(), o(k, {
                              key: 1,
                              size: "small",
                              type: "primary",
                              effect: "plain"
                            }, {
                              default: v(() => [
                                d(" \u65B0\u7248\u672C\u53C2\u8003 ")
                              ]),
                              _: 1
                            })) : f("", true),
                            s.isBackupFile ? (i(), o(k, {
                              key: 2,
                              size: "small",
                              type: "warning",
                              effect: "plain"
                            }, {
                              default: v(() => [
                                d(" .bak ")
                              ]),
                              _: 1
                            })) : f("", true),
                            s.isDirectory ? f("", true) : (i(), m("span", Ye, w(le(s.sizeBytes)), 1))
                          ])
                        ], 10, Qe);
                      }), 128))
                    ]))
                  ])), [
                    [
                      ne,
                      O.value
                    ]
                  ])
                ]),
                Z((i(), m("div", Ze, [
                  t.value ? (i(), m(F, {
                    key: 1
                  }, [
                    c("div", sa, [
                      c("div", ia, [
                        c("span", ra, w(t.value.relativePath), 1),
                        t.value.isPreserved ? (i(), o(k, {
                          key: 0,
                          size: "small",
                          type: "success"
                        }, {
                          default: v(() => [
                            d(" \u5347\u7EA7\u4FDD\u7559 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        G(t.value.fileName) ? (i(), o(k, {
                          key: 1,
                          size: "small",
                          type: "primary",
                          effect: "plain"
                        }, {
                          default: v(() => [
                            d(" \u65B0\u7248\u672C\u53C2\u8003 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isBackupFile ? (i(), o(k, {
                          key: 2,
                          size: "small",
                          type: "warning"
                        }, {
                          default: v(() => [
                            d(" \u5907\u4EFD\u53EA\u8BFB\u9884\u89C8 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        te.value ? (i(), o(k, {
                          key: 3,
                          size: "small",
                          type: "danger",
                          effect: "plain"
                        }, {
                          default: v(() => [
                            d(" \u672A\u4FDD\u5B58 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        z(k, {
                          size: "small",
                          type: "info",
                          effect: "plain"
                        }, {
                          default: v(() => [
                            d(w(t.value.encoding), 1)
                          ]),
                          _: 1
                        }),
                        c("span", na, " \u4FEE\u6539\u4E8E " + w(t.value.lastModifiedTime), 1)
                      ]),
                      c("div", oa, [
                        J.value ? (i(), o(l, {
                          key: 0,
                          type: "warning",
                          size: "small",
                          onClick: se
                        }, {
                          default: v(() => [
                            d(" \u5BF9\u6BD4 .new \u65B0\u7248\u914D\u7F6E ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.backups.length > 0 ? (i(), o(Ce, {
                          key: 1,
                          modelValue: b.value,
                          "onUpdate:modelValue": a[2] || (a[2] = (s) => b.value = s),
                          size: "small",
                          clearable: "",
                          placeholder: "\u5386\u53F2 .bak \u5907\u4EFD\u9884\u89C8",
                          class: "!w-[230px]",
                          onChange: he
                        }, {
                          default: v(() => [
                            (i(true), m(F, null, Y(t.value.backups, (s) => (i(), o(X, {
                              key: s.relativePath,
                              label: s.fileName,
                              value: s.relativePath
                            }, null, 8, [
                              "label",
                              "value"
                            ]))), 128))
                          ]),
                          _: 1
                        }, 8, [
                          "modelValue"
                        ])) : f("", true),
                        V.value && E.value ? (i(), o(l, {
                          key: 2,
                          size: "small",
                          type: "primary",
                          plain: "",
                          onClick: a[3] || (a[3] = (s) => me())
                        }, {
                          default: v(() => [
                            d(" \u4E0E\u5F53\u524D\u5BF9\u6BD4 (Diff) ")
                          ]),
                          _: 1
                        })) : f("", true),
                        V.value && E.value ? (i(), o(l, {
                          key: 3,
                          size: "small",
                          type: "warning",
                          plain: "",
                          loading: K.value,
                          onClick: xe
                        }, {
                          default: v(() => [
                            d(" \u4E00\u952E\u8FD8\u539F\u6B64\u5907\u4EFD ")
                          ]),
                          _: 1
                        }, 8, [
                          "loading"
                        ])) : f("", true),
                        t.value.isBackupFile && B.value ? (i(), o(l, {
                          key: 4,
                          size: "small",
                          onClick: a[4] || (a[4] = (s) => R(B.value, true))
                        }, {
                          default: v(() => [
                            d(" \u8FD4\u56DE\u4E3B\u6587\u4EF6 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isJson && !t.value.isReadOnly ? (i(), o(l, {
                          key: 5,
                          size: "small",
                          onClick: _e
                        }, {
                          default: v(() => [
                            d(" \u683C\u5F0F\u5316 JSON ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isJson ? (i(), o(l, {
                          key: 6,
                          size: "small",
                          loading: I.value,
                          onClick: we
                        }, {
                          default: v(() => [
                            d(" \u6821\u9A8C JSON ")
                          ]),
                          _: 1
                        }, 8, [
                          "loading"
                        ])) : f("", true),
                        z(l, {
                          type: "primary",
                          size: "small",
                          loading: T.value,
                          disabled: t.value.isReadOnly,
                          onClick: re
                        }, {
                          default: v(() => [
                            d(" \u4FDD\u5B58\u914D\u7F6E ")
                          ]),
                          _: 1
                        }, 8, [
                          "loading",
                          "disabled"
                        ])
                      ])
                    ]),
                    y.value ? (i(), o(n, {
                      key: 0,
                      type: "error",
                      "show-icon": "",
                      title: y.value,
                      onClose: a[5] || (a[5] = (s) => y.value = "")
                    }, null, 8, [
                      "title"
                    ])) : g.value ? (i(), o(n, {
                      key: 1,
                      type: "success",
                      "show-icon": "",
                      title: g.value,
                      onClose: a[6] || (a[6] = (s) => g.value = "")
                    }, null, 8, [
                      "title"
                    ])) : f("", true),
                    Z(c("textarea", {
                      "onUpdate:modelValue": a[7] || (a[7] = (s) => p.value = s),
                      readonly: t.value.isReadOnly,
                      spellcheck: "false",
                      class: ee([
                        "flex-1 w-full resize-none border-0 outline-none p-3 font-mono text-xs leading-5 bg-[#1e1e1e] text-[#d4d4d4]",
                        {
                          "opacity-85 cursor-default": t.value.isReadOnly
                        }
                      ]),
                      onKeydown: Be
                    }, null, 42, ua), [
                      [
                        Fe,
                        p.value
                      ]
                    ]),
                    c("div", ca, [
                      c("span", null, [
                        d("SHA256: "),
                        c("code", va, w(t.value.sha256.slice(0, 16)) + "...", 1)
                      ]),
                      c("span", null, "\u5927\u5C0F\uFF1A" + w(le(t.value.sizeBytes)) + " \xB7 Ctrl+S \u5FEB\u901F\u4FDD\u5B58", 1)
                    ])
                  ], 64)) : (i(), m("div", ea, la))
                ])), [
                  [
                    ne,
                    A.value
                  ]
                ])
              ]),
              e.service ? (i(), o(Ee, {
                key: 0,
                visible: S.value,
                "onUpdate:visible": a[8] || (a[8] = (s) => S.value = s),
                "service-id": e.service.id,
                "service-name": e.service.serviceName,
                mode: U.value,
                "left-relative-path": W.value,
                "right-relative-path": q.value,
                "target-relative-path": Q.value,
                "backup-relative-path": H.value,
                onApplyDraft: ke,
                onRestored: ie
              }, null, 8, [
                "visible",
                "service-id",
                "service-name",
                "mode",
                "left-relative-path",
                "right-relative-path",
                "target-relative-path",
                "backup-relative-path"
              ])) : f("", true)
            ];
          }),
          _: 1
        }, 8, [
          "modelValue",
          "title"
        ]);
      };
    }
  });
}));
export {
  ha as _,
  __tla
};
