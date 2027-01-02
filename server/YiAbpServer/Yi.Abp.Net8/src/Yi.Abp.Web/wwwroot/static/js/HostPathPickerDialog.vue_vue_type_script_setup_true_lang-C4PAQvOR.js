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
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as X, v as x, q as s, J as Y, r as y, j as Z, o, h as g, i, b as f, g as c, U as u, f as r, aQ as ee, V as k, w as te, c as h, Q as le, R as ae, S as se, T as oe, __tla as __tla_0 } from "./index-CDYRLFwy.js";
import { b as ne, __tla as __tla_1 } from "./config-DrMPLLom.js";
let Ce;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let re, ie, ue, ce, de, ve, fe, pe, me, ye, ge, he, be, _e, xe;
  re = {
    class: "flex items-center gap-2 mb-3"
  };
  ie = {
    class: "flex items-center justify-between gap-3 mb-2"
  };
  ue = {
    class: "flex items-center gap-3 text-xs text-gray-500"
  };
  ce = {
    class: "border border-gray-200 dark:border-gray-700 rounded overflow-auto",
    style: {
      height: "360px"
    }
  };
  de = {
    key: 0,
    class: "text-center text-xs text-gray-400 py-14"
  };
  ve = [
    "onClick",
    "onDblclick"
  ];
  fe = {
    class: "flex items-center gap-2 min-w-0 flex-1"
  };
  pe = {
    class: "text-sm leading-none"
  };
  me = [
    "title"
  ];
  ye = {
    key: 1,
    class: "text-gray-400 truncate"
  };
  ge = {
    class: "flex items-center gap-2 shrink-0 ml-2"
  };
  he = {
    key: 1,
    class: "text-gray-400 w-[70px] text-right"
  };
  be = {
    class: "mt-3 px-3 py-2 rounded bg-gray-50 dark:bg-gray-800 text-xs flex items-center gap-2"
  };
  _e = {
    class: "text-gray-500 shrink-0"
  };
  xe = {
    class: "font-mono text-gray-800 dark:text-gray-200 truncate"
  };
  Ce = X({
    __name: "HostPathPickerDialog",
    props: {
      visible: {
        type: Boolean
      },
      mode: {},
      initialPath: {},
      title: {}
    },
    emits: [
      "update:visible",
      "select"
    ],
    setup(M, { emit: R }) {
      const a = M, B = R, w = x({
        get: () => a.visible,
        set: (e) => B("update:visible", e)
      }), d = s(false), C = s(""), b = s(""), z = s(null), p = s(true), $ = s(false), D = s(500), E = s([]), P = s(""), _ = s(""), V = s(true), n = s(""), S = x(() => a.title ? a.title : a.mode === "directory" ? "\u9009\u62E9\u5DE5\u4F5C\u76EE\u5F55" : "\u9009\u62E9\u4E3B\u7A0B\u5E8F\u6587\u4EF6"), T = x(() => {
        const e = _.value.trim().toLowerCase();
        return E.value.filter((t) => !(a.mode === "executable" && !t.isDirectory && V.value && !t.isExecutable || e && !t.name.toLowerCase().includes(e)));
      }), H = x(() => a.mode === "directory" ? !!(n.value || b.value) : !!n.value), U = x(() => a.mode === "directory" ? n.value || b.value : n.value);
      function I(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function v(e = "") {
        return __async(this, null, function* () {
          var _a, _b, _c, _d, _e2, _f, _g;
          d.value = true, C.value = "";
          try {
            const t = yield ne(e, a.mode);
            b.value = t.data.currentPath || "", z.value = (_a = t.data.parentPath) != null ? _a : null, p.value = t.data.isDriveList, $.value = t.data.isTruncated, D.value = t.data.maxEntries, E.value = t.data.items || [], P.value = b.value, n.value = "", _.value = "";
          } catch (t) {
            if (e && e === ((_b = a.initialPath) == null ? void 0 : _b.trim())) {
              yield v("");
              return;
            }
            C.value = ((_e2 = (_d = (_c = t == null ? void 0 : t.response) == null ? void 0 : _c.data) == null ? void 0 : _d.error) == null ? void 0 : _e2.message) || ((_g = (_f = t == null ? void 0 : t.response) == null ? void 0 : _f.data) == null ? void 0 : _g.message) || (t == null ? void 0 : t.message) || "\u8BFB\u53D6\u76EE\u5F55\u5931\u8D25";
          } finally {
            d.value = false;
          }
        });
      }
      function J() {
        p.value || v(z.value || "");
      }
      function L() {
        v(P.value.trim());
      }
      function Q(e) {
        a.mode === "directory" ? e.isDirectory && (n.value = e.fullPath) : e.isDirectory || (n.value = e.fullPath);
      }
      function q(e) {
        e.isDirectory ? v(e.fullPath) : a.mode === "executable" && (n.value = e.fullPath, F());
      }
      function F() {
        const e = U.value;
        e && (B("select", e), w.value = false);
      }
      return Y(() => a.visible, (e) => {
        var _a;
        if (e) {
          V.value = true, n.value = "", _.value = "";
          const t = ((_a = a.initialPath) == null ? void 0 : _a.trim()) || "";
          v(t);
        }
      }), (e, t) => {
        const m = y("el-button"), N = y("el-input"), G = y("el-checkbox"), j = y("el-alert"), A = y("el-tag"), O = y("el-dialog"), W = Z("loading");
        return o(), g(O, {
          modelValue: w.value,
          "onUpdate:modelValue": t[5] || (t[5] = (l) => w.value = l),
          title: S.value,
          width: "760px",
          top: "7vh",
          "destroy-on-close": "",
          "append-to-body": ""
        }, {
          footer: i(() => [
            f(m, {
              onClick: t[4] || (t[4] = (l) => w.value = false)
            }, {
              default: i(() => [
                c("\u53D6\u6D88")
              ]),
              _: 1
            }),
            f(m, {
              type: "primary",
              disabled: !H.value,
              onClick: F
            }, {
              default: i(() => [
                c(u(e.mode === "directory" && !n.value && b.value ? "\u9009\u62E9\u5F53\u524D\u76EE\u5F55" : "\u786E\u5B9A\u9009\u62E9"), 1)
              ]),
              _: 1
            }, 8, [
              "disabled"
            ])
          ]),
          default: i(() => [
            r("div", re, [
              f(m, {
                size: "small",
                plain: "",
                disabled: p.value || d.value,
                onClick: t[0] || (t[0] = (l) => v(""))
              }, {
                default: i(() => [
                  c(" \u6B64\u7535\u8111 ")
                ]),
                _: 1
              }, 8, [
                "disabled"
              ]),
              f(m, {
                size: "small",
                plain: "",
                disabled: p.value || d.value,
                onClick: J
              }, {
                default: i(() => [
                  c(" \u4E0A\u4E00\u7EA7 ")
                ]),
                _: 1
              }, 8, [
                "disabled"
              ]),
              f(N, {
                modelValue: P.value,
                "onUpdate:modelValue": t[1] || (t[1] = (l) => P.value = l),
                size: "small",
                placeholder: "\u8F93\u5165\u8DEF\u5F84\u540E\u6309\u56DE\u8F66\u8DF3\u8F6C\uFF0C\u4F8B\u5982 D:\\Publish",
                clearable: "",
                class: "flex-1 font-mono",
                onKeyup: ee(L, [
                  "enter"
                ])
              }, null, 8, [
                "modelValue"
              ]),
              f(m, {
                size: "small",
                type: "primary",
                plain: "",
                loading: d.value,
                onClick: L
              }, {
                default: i(() => [
                  c(" \u8DF3\u8F6C ")
                ]),
                _: 1
              }, 8, [
                "loading"
              ])
            ]),
            r("div", ie, [
              f(N, {
                modelValue: _.value,
                "onUpdate:modelValue": t[2] || (t[2] = (l) => _.value = l),
                size: "small",
                placeholder: "\u6309\u540D\u79F0\u7B5B\u9009\u5F53\u524D\u76EE\u5F55...",
                clearable: "",
                class: "!w-[260px]"
              }, null, 8, [
                "modelValue"
              ]),
              r("div", ue, [
                e.mode === "executable" && !p.value ? (o(), g(G, {
                  key: 0,
                  modelValue: V.value,
                  "onUpdate:modelValue": t[3] || (t[3] = (l) => V.value = l),
                  size: "small"
                }, {
                  default: i(() => [
                    c(" \u4EC5\u663E\u793A\u53EF\u6267\u884C\u7A0B\u5E8F (.exe/.bat/.cmd/.ps1) ")
                  ]),
                  _: 1
                }, 8, [
                  "modelValue"
                ])) : k("", true),
                r("span", null, u(e.mode === "directory" ? "\u53CC\u51FB\u8FDB\u5165\u76EE\u5F55\uFF0C\u5355\u51FB\u9009\u4E2D\u6216\u76F4\u63A5\u9009\u62E9\u5F53\u524D\u76EE\u5F55" : "\u53CC\u51FB\u76EE\u5F55\u8FDB\u5165\uFF0C\u53CC\u51FB\u6216\u9009\u4E2D\u7A0B\u5E8F\u6587\u4EF6"), 1)
              ])
            ]),
            C.value ? (o(), g(j, {
              key: 0,
              type: "error",
              title: C.value,
              closable: false,
              "show-icon": "",
              class: "mb-2"
            }, null, 8, [
              "title"
            ])) : $.value ? (o(), g(j, {
              key: 1,
              type: "warning",
              title: `\u5F53\u524D\u76EE\u5F55\u6761\u76EE\u8D85\u8FC7 ${D.value} \u9879\uFF0C\u4EC5\u663E\u793A\u524D ${D.value} \u9879\uFF08\u5DF2\u4F18\u5148\u7F6E\u9876\u76EE\u5F55\u4E0E\u53EF\u6267\u884C\u7A0B\u5E8F\uFF09\u3002`,
              closable: false,
              class: "mb-2"
            }, null, 8, [
              "title"
            ])) : k("", true),
            te((o(), h("div", ce, [
              !d.value && !T.value.length ? (o(), h("div", de, u(p.value ? "\u672A\u63A2\u6D4B\u5230\u53EF\u7528\u78C1\u76D8\u9A71\u52A8\u5668" : "\u5F53\u524D\u76EE\u5F55\u4E0B\u6682\u65E0\u5339\u914D\u9879"), 1)) : k("", true),
              (o(true), h(le, null, ae(T.value, (l) => (o(), h("div", {
                key: l.fullPath,
                class: se([
                  "flex items-center justify-between px-3 py-2 border-b border-gray-100 dark:border-gray-800 cursor-pointer select-none text-xs transition-colors",
                  [
                    n.value === l.fullPath ? "bg-blue-50 dark:bg-blue-900/30 text-primary font-medium" : "hover:bg-gray-50 dark:hover:bg-gray-800/60"
                  ]
                ]),
                onClick: (K) => Q(l),
                onDblclick: (K) => q(l)
              }, [
                r("div", fe, [
                  r("span", pe, u(l.isDrive ? "\u{1F4BF}" : l.isDirectory ? "\u{1F4C1}" : l.isExecutable ? "\u2699\uFE0F" : "\u{1F4C4}"), 1),
                  r("span", {
                    class: "truncate",
                    title: l.fullPath
                  }, u(l.name), 9, me),
                  l.isExecutable ? (o(), g(A, {
                    key: 0,
                    size: "small",
                    type: "success",
                    effect: "light"
                  }, {
                    default: i(() => [
                      c(" \u53EF\u6267\u884C ")
                    ]),
                    _: 1
                  })) : k("", true),
                  l.description ? (o(), h("span", ye, u(l.description), 1)) : k("", true)
                ]),
                r("div", ge, [
                  l.isDirectory ? (o(), g(m, {
                    key: 0,
                    size: "small",
                    link: "",
                    type: "primary",
                    onClick: oe((K) => v(l.fullPath), [
                      "stop"
                    ])
                  }, {
                    default: i(() => [
                      c(" \u8FDB\u5165 ")
                    ]),
                    _: 2
                  }, 1032, [
                    "onClick"
                  ])) : (o(), h("span", he, u(I(l.sizeBytes)), 1))
                ])
              ], 42, ve))), 128))
            ])), [
              [
                W,
                d.value
              ]
            ]),
            r("div", be, [
              r("span", _e, u(e.mode === "directory" ? "\u5C06\u9009\u7528\u76EE\u5F55\uFF1A" : "\u5C06\u9009\u7528\u7A0B\u5E8F\uFF1A"), 1),
              r("span", xe, u(U.value || "\uFF08\u8BF7\u4ECE\u4E0A\u65B9\u5217\u8868\u4E2D\u9009\u62E9\uFF09"), 1)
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
  Ce as _,
  __tla
};
