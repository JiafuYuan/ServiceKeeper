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
import { d as de, v as I, q as v, J as fe, r as _, j as pe, o as c, h as j, i as n, b as i, g as u, U as g, f as s, c as f, Q as P, R as B, V as T, w as ve, aQ as ge, T as me, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { g as _e, c as ye, __tla as __tla_1 } from "./config-DFZwm2OB.js";
import { D as xe, __tla as __tla_2 } from "./service-D51CG3Ye.js";
let Ze;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let he, ke, be, we, Ce, Pe, De, Ve, $e, Ee, Le, ze, Se, je, Be, Te, Re, Ue, Ie, Ne, Fe, Ke, We, Ae, Me, qe, Qe, Xe, Je, Ge;
  he = s("code", null, "/**", -1);
  ke = s("code", null, ".pfx", -1);
  be = {
    class: "grid grid-cols-12 gap-3",
    style: {
      height: "490px"
    }
  };
  we = {
    class: "col-span-7 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  Ce = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex flex-col gap-2"
  };
  Pe = {
    class: "flex items-center justify-between gap-2 text-xs"
  };
  De = {
    class: "flex items-center gap-1 flex-wrap min-w-0"
  };
  Ve = s("span", {
    class: "text-gray-400"
  }, "/", -1);
  $e = {
    class: "flex items-center gap-1 shrink-0"
  };
  Ee = {
    class: "flex items-center gap-2"
  };
  Le = [
    "title"
  ];
  ze = {
    class: "flex-1 overflow-auto"
  };
  Se = {
    key: 0,
    class: "text-center text-xs text-gray-400 py-12"
  };
  je = {
    class: "flex items-center gap-2 min-w-0 flex-1"
  };
  Be = [
    "title",
    "onClick"
  ];
  Te = [
    "title"
  ];
  Re = {
    class: "flex items-center gap-2 shrink-0 ml-2"
  };
  Ue = {
    class: "text-gray-400 w-[64px] text-right"
  };
  Ie = {
    class: "col-span-5 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  Ne = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between"
  };
  Fe = {
    class: "text-xs font-medium"
  };
  Ke = {
    class: "flex gap-1"
  };
  We = {
    class: "p-2.5 border-b border-gray-200 dark:border-gray-700"
  };
  Ae = s("div", {
    class: "text-[11px] text-gray-500 mb-1.5"
  }, " \u5FEB\u6377\u52FE\u9009\u5E38\u7528\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6 / \u8BC1\u4E66\uFF1A ", -1);
  Me = {
    class: "flex flex-wrap gap-1.5"
  };
  qe = {
    class: "flex-1 overflow-auto p-2.5"
  };
  Qe = {
    key: 0,
    class: "text-center text-xs text-gray-400 py-8"
  };
  Xe = {
    key: 1,
    class: "flex flex-col gap-1.5"
  };
  Je = [
    "title"
  ];
  Ge = {
    class: "p-2.5 border-t border-gray-200 dark:border-gray-700 flex gap-2"
  };
  Ze = de({
    __name: "PreservePickerDialog",
    props: {
      visible: {
        type: Boolean
      },
      serviceId: {},
      workDirectory: {},
      modelValue: {},
      title: {}
    },
    emits: [
      "update:visible",
      "confirm"
    ],
    setup(X, { emit: J }) {
      const y = X, N = J, D = I({
        get: () => y.visible,
        set: (e) => N("update:visible", e)
      }), x = v(false), h = v(""), m = v(""), V = v(""), F = v(false), R = v(500), $ = v([]), E = v(""), b = v("all"), d = v([]), w = v(""), G = [
        ".pfx",
        ".p12",
        ".cer",
        ".crt",
        ".pem",
        ".key",
        ".jks",
        ".json",
        ".config",
        ".xml",
        ".yml",
        ".yaml",
        ".ini",
        ".env",
        ".db",
        ".sqlite",
        ".lic",
        ".license"
      ], H = [
        {
          label: "\u6240\u6709 PFX \u8BC1\u4E66 (**/*.pfx)",
          pattern: "**/*.pfx"
        },
        {
          label: "\u6240\u6709 CER/CRT \u8BC1\u4E66 (**/*.cer)",
          pattern: "**/*.cer"
        },
        {
          label: "\u6240\u6709\u79C1\u94A5 (**/*.key)",
          pattern: "**/*.key"
        },
        {
          label: "appsettings.json",
          pattern: "appsettings.json"
        },
        {
          label: "appsettings.*.json",
          pattern: "appsettings.*.json"
        },
        {
          label: "logs/**",
          pattern: "logs/**"
        },
        {
          label: "data/**",
          pattern: "data/**"
        }
      ], O = I(() => {
        if (!m.value) return [];
        const e = m.value.split("/").filter(Boolean);
        return e.map((t, r) => ({
          name: t,
          path: e.slice(0, r + 1).join("/")
        }));
      });
      function L(e) {
        return e.trim().replace(/\\/g, "/").replace(/^(\.\/)+/, "").replace(/^\/+|\/+$/g, "");
      }
      function K(e) {
        const t = L(e.relativePath);
        return e.isDirectory ? `${t}/**` : t;
      }
      function Y(e) {
        const t = K(e).toLowerCase(), r = L(e.relativePath).toLowerCase();
        return d.value.some((a) => {
          const o = a.trim().replace(/\\/g, "/").toLowerCase();
          return !!(o === t || e.isDirectory && (o === `${r}/` || o === r));
        });
      }
      function z(e) {
        const t = e.trim().replace(/\\/g, "/").replace(/^(\.\/)+/, "").replace(/^\/+/, "");
        let r = "^", a = 0;
        for (; a < t.length; ) {
          const o = t[a];
          if (o === "*") if (t[a + 1] === "*") {
            for (; t[a] === "*"; ) a++;
            t[a] === "/" ? (r += "(?:.*/)?", a++) : r += ".*";
          } else r += "[^/]*", a++;
          else o === "?" ? (r += "[^/]", a++) : ".+^$()|[]{}\\".includes(o) ? (r += `\\${o}`, a++) : (r += o, a++);
        }
        return r += "$", new RegExp(r, "i");
      }
      function Z(e, t, r) {
        const a = L(e);
        if (!a) return false;
        let o = r.trim().replace(/\\/g, "/").replace(/^(\.\/)+/, "").replace(/^\/+/, "");
        if (!o) return false;
        if (o.endsWith("/")) {
          const p = o.slice(0, -1);
          return t && z(p).test(a) ? true : z(`${p}/**`).test(a);
        }
        if (o.endsWith("/**")) {
          const p = o.slice(0, -3);
          if (t && p && z(p).test(a)) return true;
        }
        return z(o).test(a);
      }
      function W(e) {
        for (const t of d.value) if (Z(e.relativePath, e.isDirectory, t)) return t;
        return null;
      }
      const A = I(() => {
        const e = E.value.trim().toLowerCase();
        return $.value.filter((t) => {
          if (b.value === "dirs" && !t.isDirectory) return false;
          if (b.value === "sensitive") {
            if (t.isDirectory) return true;
            const r = t.name.toLowerCase();
            if (!G.some((a) => r.endsWith(a))) return false;
          }
          return !(e && !t.name.toLowerCase().includes(e));
        });
      });
      function ee(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function U(e) {
        const t = e.trim();
        if (!t) return;
        d.value.some((a) => a.toLowerCase() === t.toLowerCase()) || d.value.push(t);
      }
      function M(e) {
        d.value = d.value.filter((t) => t.toLowerCase() !== e.toLowerCase());
      }
      function te(e, t) {
        const r = K(e), a = L(e.relativePath).toLowerCase();
        t ? U(r) : d.value = d.value.filter((o) => {
          const p = o.trim().replace(/\\/g, "/").toLowerCase();
          return !(p === r.toLowerCase() || e.isDirectory && (p === `${a}/` || p === a));
        });
      }
      function S(e) {
        return d.value.some((t) => t.toLowerCase() === e.toLowerCase());
      }
      function le(e) {
        S(e) ? M(e) : U(e);
      }
      function q() {
        const e = w.value.trim();
        e && (U(e), w.value = "");
      }
      function ae() {
        d.value = [
          ...xe
        ];
      }
      function re() {
        d.value = [];
      }
      function k(e = "") {
        return __async(this, null, function* () {
          var _a, _b, _c, _d, _e2, _f;
          const t = ((_a = y.workDirectory) == null ? void 0 : _a.trim()) || "";
          if (!y.serviceId && !t) {
            h.value = "\u8BF7\u5148\u586B\u5199\u6709\u6548\u7684\u5DE5\u4F5C\u76EE\u5F55\uFF08\u7EDD\u5BF9\u8DEF\u5F84\uFF09\uFF0C\u518D\u4ECE\u76EE\u5F55\u4E2D\u9009\u62E9\u6587\u4EF6\u3002", $.value = [];
            return;
          }
          x.value = true, h.value = "";
          try {
            const r = y.serviceId ? yield _e(y.serviceId, e) : yield ye(t, e);
            $.value = r.data.items || [], m.value = r.data.currentSubPath || "", V.value = r.data.workDirectory || t, F.value = r.data.isTruncated, R.value = r.data.maxEntries;
          } catch (r) {
            h.value = ((_d = (_c = (_b = r == null ? void 0 : r.response) == null ? void 0 : _b.data) == null ? void 0 : _c.error) == null ? void 0 : _d.message) || ((_f = (_e2 = r == null ? void 0 : r.response) == null ? void 0 : _e2.data) == null ? void 0 : _f.message) || (r == null ? void 0 : r.message) || "\u8BFB\u53D6\u7A0B\u5E8F\u76EE\u5F55\u5931\u8D25\uFF0C\u8BF7\u786E\u8BA4\u5DE5\u4F5C\u76EE\u5F55\u8DEF\u5F84\u5B58\u5728\u4E14\u6709\u6743\u9650\u8BBF\u95EE\u3002", $.value = [];
          } finally {
            x.value = false;
          }
        });
      }
      function se() {
        if (!m.value) return;
        const e = m.value.split("/").filter(Boolean);
        e.pop(), k(e.join("/"));
      }
      function oe() {
        N("confirm", [
          ...d.value
        ]), D.value = false;
      }
      return fe(() => y.visible, (e) => {
        e && (d.value = [
          ...y.modelValue || []
        ], E.value = "", b.value = "all", w.value = "", m.value = "", k(""));
      }), (e, t) => {
        const r = _("el-alert"), a = _("el-button"), o = _("el-input"), p = _("el-radio-button"), ne = _("el-radio-group"), ie = _("el-checkbox"), Q = _("el-tag"), ce = _("el-dialog"), ue = pe("loading");
        return c(), j(ce, {
          modelValue: D.value,
          "onUpdate:modelValue": t[6] || (t[6] = (l) => D.value = l),
          title: e.title || "\u4ECE\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9\u4E0D\u66FF\u6362 / \u4E0D\u5220\u9664\u7684\u76EE\u5F55\u548C\u6587\u4EF6",
          width: "960px",
          top: "5vh",
          "destroy-on-close": "",
          "append-to-body": ""
        }, {
          footer: n(() => [
            i(a, {
              onClick: t[5] || (t[5] = (l) => D.value = false)
            }, {
              default: n(() => [
                u("\u53D6\u6D88")
              ]),
              _: 1
            }),
            i(a, {
              type: "primary",
              onClick: oe
            }, {
              default: n(() => [
                u(" \u786E\u8BA4\u5E94\u7528\uFF08" + g(d.value.length) + " \u9879\u89C4\u5219\uFF09 ", 1)
              ]),
              _: 1
            })
          ]),
          default: n(() => [
            i(r, {
              type: "info",
              closable: false,
              "show-icon": "",
              class: "mb-3"
            }, {
              title: n(() => [
                u(" \u52FE\u9009\u7684\u76EE\u5F55\uFF08\u81EA\u52A8\u6DFB\u52A0 "),
                he,
                u("\uFF09\u4E0E\u6587\u4EF6\u5728\u66F4\u65B0\u7A0B\u5E8F\u65F6\u4F1A\u88AB\u4E25\u683C\u4FDD\u62A4\uFF1A\u65E2\u4E0D\u4F1A\u88AB\u65B0\u5305\u8986\u76D6\uFF0C\u4E5F\u4E0D\u4F1A\u56E0\u65B0\u5305\u7F3A\u5C11\u8BE5\u6587\u4EF6\uFF08\u5982\u7EBF\u4E0A "),
                ke,
                u(" \u8BC1\u4E66\u3001\u4E0A\u4F20\u76EE\u5F55\u7B49\uFF09\u800C\u88AB\u5220\u9664\u3002 ")
              ]),
              _: 1
            }),
            s("div", be, [
              s("div", we, [
                s("div", Ce, [
                  s("div", Pe, [
                    s("div", De, [
                      i(a, {
                        size: "small",
                        link: "",
                        type: "primary",
                        onClick: t[0] || (t[0] = (l) => k(""))
                      }, {
                        default: n(() => [
                          u(" \u6839\u76EE\u5F55 ")
                        ]),
                        _: 1
                      }),
                      (c(true), f(P, null, B(O.value, (l) => (c(), f(P, {
                        key: l.path
                      }, [
                        Ve,
                        i(a, {
                          size: "small",
                          link: "",
                          type: "primary",
                          onClick: (C) => k(l.path)
                        }, {
                          default: n(() => [
                            u(g(l.name), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "onClick"
                        ])
                      ], 64))), 128))
                    ]),
                    s("div", $e, [
                      i(a, {
                        size: "small",
                        plain: "",
                        disabled: !m.value || x.value,
                        onClick: se
                      }, {
                        default: n(() => [
                          u(" \u4E0A\u4E00\u7EA7 ")
                        ]),
                        _: 1
                      }, 8, [
                        "disabled"
                      ]),
                      i(a, {
                        size: "small",
                        plain: "",
                        loading: x.value,
                        onClick: t[1] || (t[1] = (l) => k(m.value))
                      }, {
                        default: n(() => [
                          u(" \u5237\u65B0 ")
                        ]),
                        _: 1
                      }, 8, [
                        "loading"
                      ])
                    ])
                  ]),
                  s("div", Ee, [
                    i(o, {
                      modelValue: E.value,
                      "onUpdate:modelValue": t[2] || (t[2] = (l) => E.value = l),
                      size: "small",
                      placeholder: "\u7B5B\u9009\u5F53\u524D\u76EE\u5F55\u6587\u4EF6\u540D...",
                      clearable: "",
                      class: "flex-1"
                    }, null, 8, [
                      "modelValue"
                    ]),
                    i(ne, {
                      modelValue: b.value,
                      "onUpdate:modelValue": t[3] || (t[3] = (l) => b.value = l),
                      size: "small"
                    }, {
                      default: n(() => [
                        i(p, {
                          value: "all"
                        }, {
                          default: n(() => [
                            u("\u5168\u90E8")
                          ]),
                          _: 1
                        }),
                        i(p, {
                          value: "dirs"
                        }, {
                          default: n(() => [
                            u("\u4EC5\u76EE\u5F55")
                          ]),
                          _: 1
                        }),
                        i(p, {
                          value: "sensitive"
                        }, {
                          default: n(() => [
                            u("\u914D\u7F6E/\u8BC1\u4E66")
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue"
                    ])
                  ]),
                  V.value ? (c(), f("div", {
                    key: 0,
                    class: "text-[11px] text-gray-400 font-mono truncate",
                    title: V.value
                  }, " \u76EE\u5F55\uFF1A" + g(V.value), 9, Le)) : T("", true)
                ]),
                h.value ? (c(), j(r, {
                  key: 0,
                  type: "error",
                  title: h.value,
                  closable: false,
                  "show-icon": "",
                  class: "m-2"
                }, null, 8, [
                  "title"
                ])) : F.value ? (c(), j(r, {
                  key: 1,
                  type: "warning",
                  title: `\u5F53\u524D\u76EE\u5F55\u6761\u76EE\u8D85\u8FC7 ${R.value} \u9879\uFF0C\u4EC5\u663E\u793A\u524D ${R.value} \u9879\uFF1B\u53EF\u70B9\u51FB\u5B50\u76EE\u5F55\u6DF1\u5165\u9009\u62E9\u6216\u4F7F\u7528\u53F3\u4FA7\u901A\u914D\u89C4\u5219\u3002`,
                  closable: false,
                  class: "m-2"
                }, null, 8, [
                  "title"
                ])) : T("", true),
                ve((c(), f("div", ze, [
                  !x.value && !h.value && !A.value.length ? (c(), f("div", Se, " \u5F53\u524D\u76EE\u5F55\u4E0B\u6682\u65E0\u5339\u914D\u6761\u76EE ")) : T("", true),
                  (c(true), f(P, null, B(A.value, (l) => (c(), f("div", {
                    key: l.relativePath,
                    class: "flex items-center justify-between px-3 py-1.5 border-b border-gray-100 dark:border-gray-800 hover:bg-gray-50 dark:hover:bg-gray-800/60 text-xs"
                  }, [
                    s("div", je, [
                      i(ie, {
                        "model-value": Y(l),
                        onChange: (C) => te(l, !!C)
                      }, null, 8, [
                        "model-value",
                        "onChange"
                      ]),
                      l.isDirectory ? (c(), f("span", {
                        key: 0,
                        class: "cursor-pointer text-primary hover:underline font-medium truncate",
                        title: `\u70B9\u51FB\u8FDB\u5165\u76EE\u5F55\uFF1A${l.relativePath}`,
                        onClick: (C) => k(l.relativePath)
                      }, " \u{1F4C1} " + g(l.name), 9, Be)) : (c(), f("span", {
                        key: 1,
                        class: "truncate text-gray-700 dark:text-gray-200",
                        title: l.relativePath
                      }, " \u{1F4C4} " + g(l.name), 9, Te))
                    ]),
                    s("div", Re, [
                      W(l) ? (c(), j(Q, {
                        key: 0,
                        size: "small",
                        type: "success",
                        effect: "light",
                        title: `\u547D\u4E2D\u89C4\u5219\uFF1A${W(l)}`
                      }, {
                        default: n(() => [
                          u(" \u5DF2\u4FDD\u62A4 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "title"
                      ])) : T("", true),
                      s("span", Ue, g(l.isDirectory ? "\u76EE\u5F55" : ee(l.sizeBytes)), 1)
                    ])
                  ]))), 128))
                ])), [
                  [
                    ue,
                    x.value
                  ]
                ])
              ]),
              s("div", Ie, [
                s("div", Ne, [
                  s("span", Fe, " \u5DF2\u9009\u4FDD\u7559\u89C4\u5219\uFF08" + g(d.value.length) + " \u9879\uFF09 ", 1),
                  s("div", Ke, [
                    i(a, {
                      size: "small",
                      link: "",
                      type: "primary",
                      onClick: ae
                    }, {
                      default: n(() => [
                        u(" \u6062\u590D\u9ED8\u8BA4 ")
                      ]),
                      _: 1
                    }),
                    i(a, {
                      size: "small",
                      link: "",
                      type: "danger",
                      onClick: re
                    }, {
                      default: n(() => [
                        u(" \u6E05\u7A7A ")
                      ]),
                      _: 1
                    })
                  ])
                ]),
                s("div", We, [
                  Ae,
                  s("div", Me, [
                    (c(), f(P, null, B(H, (l) => i(Q, {
                      key: l.pattern,
                      size: "small",
                      type: S(l.pattern) ? "success" : "info",
                      effect: S(l.pattern) ? "dark" : "plain",
                      class: "cursor-pointer select-none",
                      onClick: (C) => le(l.pattern)
                    }, {
                      default: n(() => [
                        u(g(S(l.pattern) ? "\u2713 " : "+ ") + g(l.label), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "type",
                      "effect",
                      "onClick"
                    ])), 64))
                  ])
                ]),
                s("div", qe, [
                  d.value.length ? (c(), f("div", Xe, [
                    (c(true), f(P, null, B(d.value, (l) => (c(), f("div", {
                      key: l,
                      class: "flex items-center justify-between px-2 py-1 rounded bg-gray-50 dark:bg-gray-800 text-xs"
                    }, [
                      s("span", {
                        class: "font-mono truncate",
                        title: l
                      }, g(l), 9, Je),
                      i(a, {
                        size: "small",
                        link: "",
                        type: "danger",
                        onClick: (C) => M(l)
                      }, {
                        default: n(() => [
                          u(" \u79FB\u9664 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "onClick"
                      ])
                    ]))), 128))
                  ])) : (c(), f("div", Qe, " \u6682\u672A\u9009\u62E9\u4EFB\u4F55\u4FDD\u7559\u89C4\u5219\uFF0C\u5347\u7EA7\u65F6\u5C06\u5B8C\u5168\u6309\u65B0\u5305\u66FF\u6362\u76EE\u5F55\u5185\u5BB9 "))
                ]),
                s("div", Ge, [
                  i(o, {
                    modelValue: w.value,
                    "onUpdate:modelValue": t[4] || (t[4] = (l) => w.value = l),
                    size: "small",
                    placeholder: "\u53EF\u9009\uFF1A\u624B\u52A8\u8865\u5145\u901A\u914D\u7B26\uFF08\u5982 **/*.pfx\uFF09",
                    onKeyup: ge(me(q, [
                      "prevent"
                    ]), [
                      "enter"
                    ])
                  }, null, 8, [
                    "modelValue",
                    "onKeyup"
                  ]),
                  i(a, {
                    size: "small",
                    type: "primary",
                    plain: "",
                    onClick: q
                  }, {
                    default: n(() => [
                      u(" \u6DFB\u52A0 ")
                    ]),
                    _: 1
                  })
                ])
              ])
            ])
          ]),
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
  Ze as _,
  __tla
};
